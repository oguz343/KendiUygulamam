using KendiUygulamam.Data;
using KendiUygulamam.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KendiUygulamam.Controllers;

public class AuthorsController : Controller
{
    private readonly ApplicationDbContext _context;

    public AuthorsController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index(string? searchTerm)
    {
        var query = _context.Authors
            .Where(x => x.IsActive)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            query = query.Where(x => x.Name.Contains(searchTerm) || x.Surname.Contains(searchTerm));
        }

        var authors = await query
            .OrderBy(x => x.Name)
            .ThenBy(x => x.Surname)
            .ToListAsync();

        ViewBag.SearchTerm = searchTerm;
        return View(authors);
    }

    public async Task<IActionResult> Passive()
    {
        var authors = await _context.Authors
            .Where(x => !x.IsActive)
            .OrderBy(x => x.Name)
            .ThenBy(x => x.Surname)
            .ToListAsync();

        return View(authors);
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Author author)
    {
        if (!ModelState.IsValid)
            return View(author);

        _context.Authors.Add(author);
        await _context.SaveChangesAsync();

        TempData["Success"] = "Yazar başarıyla eklendi.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var author = await _context.Authors.FindAsync(id);
        if (author == null) return NotFound();

        return View(author);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Author author)
    {
        if (id != author.Id) return NotFound();

        if (!ModelState.IsValid)
            return View(author);

        _context.Authors.Update(author);
        await _context.SaveChangesAsync();

        TempData["Success"] = "Yazar başarıyla güncellendi.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var author = await _context.Authors.FirstOrDefaultAsync(x => x.Id == id);
        if (author == null) return NotFound();

        return View(author);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var author = await _context.Authors.FirstOrDefaultAsync(x => x.Id == id);

        if (author == null)
            return NotFound();

        bool hasBooksCurrentlyOnLoan = await _context.Books
            .Where(x => x.AuthorId == id && x.IsActive)
            .AnyAsync(x => x.Borrows.Any(b => !b.IsReturned));

        if (hasBooksCurrentlyOnLoan)
        {
            TempData["Error"] = "Bu yazara ait ödünçte aktif kitap bulunduğu için pasife alınamaz.";
            return RedirectToAction(nameof(Index));
        }

        author.IsActive = false;
        await _context.SaveChangesAsync();

        TempData["Success"] = "Yazar başarıyla pasife alındı.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Activate(int id)
    {
        var author = await _context.Authors.FirstOrDefaultAsync(x => x.Id == id);

        if (author == null)
            return NotFound();

        author.IsActive = true;
        await _context.SaveChangesAsync();

        TempData["Success"] = "Yazar tekrar aktif hale getirildi.";
        return RedirectToAction(nameof(Passive));
    }
}