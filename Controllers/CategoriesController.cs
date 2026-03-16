using KendiUygulamam.Data;
using KendiUygulamam.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KendiUygulamam.Controllers;

public class CategoriesController : Controller
{
    private readonly ApplicationDbContext _context;

    public CategoriesController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index(string? searchTerm)
    {
       var query = _context.Categories
    .Where(x => x.IsActive)
    .AsQueryable();

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            query = query.Where(x => x.CategoryName.Contains(searchTerm));
        }

        var categories = await query
            .OrderBy(x => x.CategoryName)
            .ToListAsync();

        ViewBag.SearchTerm = searchTerm;
        return View(categories);
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Category category)
    {
        if (!ModelState.IsValid)
            return View(category);

        bool exists = await _context.Categories
            .AnyAsync(x => x.CategoryName.ToLower() == category.CategoryName.ToLower());

        if (exists)
        {
            ModelState.AddModelError("CategoryName", "Bu kategori zaten mevcut.");
            return View(category);
        }

        _context.Categories.Add(category);
        await _context.SaveChangesAsync();

        TempData["Success"] = "Kategori başarıyla eklendi.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var category = await _context.Categories.FindAsync(id);
        if (category == null) return NotFound();

        return View(category);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Category category)
    {
        if (id != category.Id) return NotFound();

        if (!ModelState.IsValid)
            return View(category);

        bool exists = await _context.Categories
            .AnyAsync(x => x.Id != category.Id &&
                           x.CategoryName.ToLower() == category.CategoryName.ToLower());

        if (exists)
        {
            ModelState.AddModelError("CategoryName", "Bu kategori adı zaten kullanılıyor.");
            return View(category);
        }

        _context.Categories.Update(category);
        await _context.SaveChangesAsync();

        TempData["Success"] = "Kategori başarıyla güncellendi.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var category = await _context.Categories
            .FirstOrDefaultAsync(x => x.Id == id);

        if (category == null) return NotFound();

        return View(category);
    }

   [HttpPost, ActionName("Delete")]
[ValidateAntiForgeryToken]
public async Task<IActionResult> DeleteConfirmed(int id)
{
    var category = await _context.Categories.FirstOrDefaultAsync(x => x.Id == id);

    if (category == null)
        return NotFound();

    bool hasBooksCurrentlyOnLoan = await _context.Books
        .Where(x => x.CategoryId == id && x.IsActive)
        .AnyAsync(x => x.Borrows.Any(b => !b.IsReturned));

    if (hasBooksCurrentlyOnLoan)
    {
        TempData["Error"] = "Bu kategoriye ait ödünçte aktif kitap bulunduğu için pasife alınamaz.";
        return RedirectToAction(nameof(Index));
    }

    category.IsActive = false;
    await _context.SaveChangesAsync();

    TempData["Success"] = "Kategori başarıyla pasife alındı.";
    return RedirectToAction(nameof(Index));
}
public async Task<IActionResult> Passive()
{
    var categories = await _context.Categories
        .Where(x => !x.IsActive)
        .OrderBy(x => x.CategoryName)
        .ToListAsync();

    return View(categories);
}

[HttpPost]
[ValidateAntiForgeryToken]
public async Task<IActionResult> Activate(int id)
{
    var category = await _context.Categories.FirstOrDefaultAsync(x => x.Id == id);

    if (category == null)
        return NotFound();

    category.IsActive = true;
    await _context.SaveChangesAsync();

    TempData["Success"] = "Kategori tekrar aktif hale getirildi.";
    return RedirectToAction(nameof(Passive));
}
}