using KendiUygulamam.Data;
using KendiUygulamam.Models;
using KendiUygulamam.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace KendiUygulamam.Controllers;

public class MembersController : Controller
{
    private readonly ApplicationDbContext _context;
    private const int PageSize = 10;

    public MembersController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index(string? searchTerm, int page = 1)
    {
        var query = _context.Members
            .Where(x => x.IsActive)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            query = query.Where(x =>
                x.Name.Contains(searchTerm) ||
                x.Surname.Contains(searchTerm) ||
                x.TC.Contains(searchTerm) ||
                x.SchoolNumber.Contains(searchTerm));
        }

        var totalItems = await query.CountAsync();

        var members = await query
            .OrderBy(x => x.Name)
            .ThenBy(x => x.Surname)
            .Skip((page - 1) * PageSize)
            .Take(PageSize)
            .ToListAsync();

        var vm = new MemberListViewModel
        {
            SearchTerm = searchTerm,
            PagedMembers = new PagedResult<Member>
            {
                Items = members,
                PageNumber = page,
                PageSize = PageSize,
                TotalItems = totalItems
            }
        };

        return View(vm);
    }

    public IActionResult Create()
    {
        PopulateClassAndSectionLists();
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Member member, string? selectedSection)
    {
        if (string.IsNullOrWhiteSpace(selectedSection))
        {
            ModelState.AddModelError("selectedSection", "Şube zorunludur.");
        }

        if (!ModelState.IsValid)
        {
            PopulateClassAndSectionLists(member.Class, selectedSection);
            return View(member);
        }

        bool tcExists = await _context.Members.AnyAsync(x => x.TC == member.TC);
        if (tcExists)
        {
            ModelState.AddModelError("TC", "Bu TC zaten kayıtlı.");
            PopulateClassAndSectionLists(member.Class, selectedSection);
            return View(member);
        }

        bool schoolExists = await _context.Members.AnyAsync(x => x.SchoolNumber == member.SchoolNumber);
        if (schoolExists)
        {
            ModelState.AddModelError("SchoolNumber", "Bu okul numarası zaten kayıtlı.");
            PopulateClassAndSectionLists(member.Class, selectedSection);
            return View(member);
        }

        member.Class = $"{member.Class}/{selectedSection}";

        _context.Members.Add(member);
        await _context.SaveChangesAsync();

        TempData["Success"] = "Üye başarıyla eklendi.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var member = await _context.Members.FindAsync(id);
        if (member == null) return NotFound();

        var (classValue, sectionValue) = ParseClassAndSection(member.Class);
        member.Class = classValue;

        PopulateClassAndSectionLists(classValue, sectionValue);
        return View(member);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Member member, string? selectedSection)
    {
        if (id != member.Id) return NotFound();

        if (string.IsNullOrWhiteSpace(selectedSection))
        {
            ModelState.AddModelError("selectedSection", "Şube zorunludur.");
        }

        if (!ModelState.IsValid)
        {
            PopulateClassAndSectionLists(member.Class, selectedSection);
            return View(member);
        }

        bool tcExists = await _context.Members.AnyAsync(x => x.Id != member.Id && x.TC == member.TC);
        if (tcExists)
        {
            ModelState.AddModelError("TC", "Bu TC başka bir üyede kayıtlı.");
            PopulateClassAndSectionLists(member.Class, selectedSection);
            return View(member);
        }

        bool schoolExists = await _context.Members.AnyAsync(x => x.Id != member.Id && x.SchoolNumber == member.SchoolNumber);
        if (schoolExists)
        {
            ModelState.AddModelError("SchoolNumber", "Bu okul numarası başka bir üyede kayıtlı.");
            PopulateClassAndSectionLists(member.Class, selectedSection);
            return View(member);
        }

        member.Class = $"{member.Class}/{selectedSection}";

        _context.Members.Update(member);
        await _context.SaveChangesAsync();

        TempData["Success"] = "Üye başarıyla güncellendi.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var member = await _context.Members.FindAsync(id);
        if (member == null) return NotFound();

        return View(member);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var member = await _context.Members
            .Include(x => x.Borrows)
            .Include(x => x.BookHistories)
            .FirstOrDefaultAsync(x => x.Id == id);

        if (member == null)
            return NotFound();

        bool hasActiveBorrow = member.Borrows.Any(x => !x.IsReturned);
        if (hasActiveBorrow)
        {
            TempData["Error"] = "Üyenin aktif ödünçte kitabı olduğu için pasife alınamaz.";
            return RedirectToAction(nameof(Index));
        }

        member.IsActive = false;
        await _context.SaveChangesAsync();

        TempData["Success"] = "Üye başarıyla pasife alındı.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Passive()
    {
        var members = await _context.Members
            .Where(x => !x.IsActive)
            .OrderBy(x => x.Name)
            .ThenBy(x => x.Surname)
            .ToListAsync();

        return View(members);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Activate(int id)
    {
        var member = await _context.Members.FirstOrDefaultAsync(x => x.Id == id);

        if (member == null)
            return NotFound();

        member.IsActive = true;
        await _context.SaveChangesAsync();

        TempData["Success"] = "Üye tekrar aktif hale getirildi.";
        return RedirectToAction(nameof(Passive));
    }

    private void PopulateClassAndSectionLists(string? selectedClass = null, string? selectedSection = null)
    {
        ViewBag.ClassList = new List<SelectListItem>
        {
            new SelectListItem { Value = "4", Text = "4. Sınıf", Selected = selectedClass == "4" },
            new SelectListItem { Value = "5", Text = "5. Sınıf", Selected = selectedClass == "5" },
            new SelectListItem { Value = "6", Text = "6. Sınıf", Selected = selectedClass == "6" },
            new SelectListItem { Value = "7", Text = "7. Sınıf", Selected = selectedClass == "7" },
            new SelectListItem { Value = "8", Text = "8. Sınıf", Selected = selectedClass == "8" },
            new SelectListItem { Value = "9", Text = "9. Sınıf", Selected = selectedClass == "9" },
            new SelectListItem { Value = "10", Text = "10. Sınıf", Selected = selectedClass == "10" },
            new SelectListItem { Value = "11", Text = "11. Sınıf", Selected = selectedClass == "11" },
            new SelectListItem { Value = "12", Text = "12. Sınıf", Selected = selectedClass == "12" }
        };

        ViewBag.SectionList = new List<SelectListItem>
        {
            new SelectListItem { Value = "A", Text = "A", Selected = selectedSection == "A" },
            new SelectListItem { Value = "B", Text = "B", Selected = selectedSection == "B" },
            new SelectListItem { Value = "C", Text = "C", Selected = selectedSection == "C" },
            new SelectListItem { Value = "D", Text = "D", Selected = selectedSection == "D" },
            new SelectListItem { Value = "E", Text = "E", Selected = selectedSection == "E" },
            new SelectListItem { Value = "F", Text = "F", Selected = selectedSection == "F" },
            new SelectListItem { Value = "G", Text = "G", Selected = selectedSection == "G" },
            new SelectListItem { Value = "H", Text = "H", Selected = selectedSection == "H" }
        };
    }

    private (string classValue, string sectionValue) ParseClassAndSection(string? classText)
    {
        if (string.IsNullOrWhiteSpace(classText))
            return (string.Empty, string.Empty);

        var parts = classText.Split('/');

        var classValue = parts.Length > 0 ? parts[0].Trim() : string.Empty;
        var sectionValue = parts.Length > 1 ? parts[1].Trim() : string.Empty;

        return (classValue, sectionValue);
    }
}