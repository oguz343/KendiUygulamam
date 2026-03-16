using KendiUygulamam.Data;
using KendiUygulamam.Models;
using KendiUygulamam.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace KendiUygulamam.Controllers;

public class BooksController : Controller
{
    private readonly ApplicationDbContext _context;
    private const int PageSize = 10;

    public BooksController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index(string? searchTerm, int? categoryId, int? authorId, int page = 1)
    {
       var query = _context.Books
    .Include(x => x.Category)
    .Include(x => x.Author)
    .Where(x => x.IsActive)
    .AsQueryable();

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            query = query.Where(x => x.BookName.Contains(searchTerm));
        }

        if (categoryId.HasValue && categoryId > 0)
        {
            query = query.Where(x => x.CategoryId == categoryId);
        }

        if (authorId.HasValue && authorId > 0)
        {
            query = query.Where(x => x.AuthorId == authorId);
        }

        var totalItems = await query.CountAsync();

        var books = await query
            .OrderBy(x => x.BookName)
            .Skip((page - 1) * PageSize)
            .Take(PageSize)
            .ToListAsync();

        var vm = new BookListViewModel
        {
            SearchTerm = searchTerm,
            CategoryId = categoryId,
            AuthorId = authorId,
            PagedBooks = new PagedResult<Book>
            {
                Items = books,
                PageNumber = page,
                PageSize = PageSize,
                TotalItems = totalItems
            },
            Categories = await _context.Categories
                .OrderBy(x => x.CategoryName)
                .Select(x => new SelectListItem
                {
                    Value = x.Id.ToString(),
                    Text = x.CategoryName
                })
                .ToListAsync(),
            Authors = await _context.Authors
                .OrderBy(x => x.Name)
                .ThenBy(x => x.Surname)
                .Select(x => new SelectListItem
                {
                    Value = x.Id.ToString(),
                    Text = x.Name + " " + x.Surname
                })
                .ToListAsync()
        };

        return View(vm);
    }

    public async Task<IActionResult> Create()
    {
        await LoadDropdowns();
        return View(new Book());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Book book)
    {
        if (!ModelState.IsValid)
        {
            await LoadDropdowns();
            return View(book);
        }

        _context.Books.Add(book);
        await _context.SaveChangesAsync();

        TempData["Success"] = "Kitap başarıyla eklendi.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var book = await _context.Books.FindAsync(id);
        if (book == null) return NotFound();

        await LoadDropdowns();
        return View(book);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Book book)
    {
        if (id != book.Id) return NotFound();

        if (!ModelState.IsValid)
        {
            await LoadDropdowns();
            return View(book);
        }

        _context.Books.Update(book);
        await _context.SaveChangesAsync();

        TempData["Success"] = "Kitap başarıyla güncellendi.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var book = await _context.Books
            .Include(x => x.Category)
            .Include(x => x.Author)
            .FirstOrDefaultAsync(x => x.Id == id);

        if (book == null) return NotFound();

        return View(book);
    }

  [HttpPost, ActionName("Delete")]
[ValidateAntiForgeryToken]
public async Task<IActionResult> DeleteConfirmed(int id)
{
    var book = await _context.Books
        .Include(x => x.Borrows)
        .Include(x => x.BookHistories)
        .FirstOrDefaultAsync(x => x.Id == id);

    if (book == null)
        return NotFound();

    bool hasActiveBorrow = book.Borrows.Any(x => !x.IsReturned);
    if (hasActiveBorrow)
    {
        TempData["Error"] = "Bu kitap şu anda ödünçte olduğu için pasife alınamaz.";
        return RedirectToAction(nameof(Index));
    }

    book.IsActive = false;
    await _context.SaveChangesAsync();

    TempData["Success"] = "Kitap başarıyla pasife alındı.";
    return RedirectToAction(nameof(Index));
}

  private async Task LoadDropdowns()
{
    ViewBag.Categories = await _context.Categories
        .Where(x => x.IsActive)
        .OrderBy(x => x.CategoryName)
        .ToListAsync();

    ViewBag.Authors = await _context.Authors
        .Where(x => x.IsActive)
        .OrderBy(x => x.Name)
        .ThenBy(x => x.Surname)
        .ToListAsync();
}
    public async Task<IActionResult> History(int id)
{
    var book = await _context.Books
        .Include(x => x.BookHistories)
        .ThenInclude(x => x.Member)
        .FirstOrDefaultAsync(x => x.Id == id);

    if (book == null)
        return NotFound();

    return View(book);
}
public async Task<IActionResult> Passive()
{
    var books = await _context.Books
        .Include(x => x.Category)
        .Include(x => x.Author)
        .Where(x => !x.IsActive)
        .OrderBy(x => x.BookName)
        .ToListAsync();

    return View(books);
}

[HttpPost]
[ValidateAntiForgeryToken]
public async Task<IActionResult> Activate(int id)
{
    var book = await _context.Books.FirstOrDefaultAsync(x => x.Id == id);

    if (book == null)
        return NotFound();

    book.IsActive = true;
    await _context.SaveChangesAsync();

    TempData["Success"] = "Kitap tekrar aktif hale getirildi.";
    return RedirectToAction(nameof(Passive));
}
}