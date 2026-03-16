using KendiUygulamam.Data;
using KendiUygulamam.Models;
using KendiUygulamam.ViewModels;
using Microsoft.AspNetCore.Mvc;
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
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Member member)
    {
        if (!ModelState.IsValid)
            return View(member);

        bool tcExists = await _context.Members.AnyAsync(x => x.TC == member.TC);
        if (tcExists)
        {
            ModelState.AddModelError("TC", "Bu TC zaten kayıtlı.");
            return View(member);
        }

        bool schoolExists = await _context.Members.AnyAsync(x => x.SchoolNumber == member.SchoolNumber);
        if (schoolExists)
        {
            ModelState.AddModelError("SchoolNumber", "Bu okul numarası zaten kayıtlı.");
            return View(member);
        }

        _context.Members.Add(member);
        await _context.SaveChangesAsync();

        TempData["Success"] = "Üye başarıyla eklendi.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var member = await _context.Members.FindAsync(id);
        if (member == null) return NotFound();

        return View(member);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Member member)
    {
        if (id != member.Id) return NotFound();

        if (!ModelState.IsValid)
            return View(member);

        bool tcExists = await _context.Members.AnyAsync(x => x.Id != member.Id && x.TC == member.TC);
        if (tcExists)
        {
            ModelState.AddModelError("TC", "Bu TC başka bir üyede kayıtlı.");
            return View(member);
        }

        bool schoolExists = await _context.Members.AnyAsync(x => x.Id != member.Id && x.SchoolNumber == member.SchoolNumber);
        if (schoolExists)
        {
            ModelState.AddModelError("SchoolNumber", "Bu okul numarası başka bir üyede kayıtlı.");
            return View(member);
        }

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
}