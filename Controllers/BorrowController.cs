using KendiUygulamam.Data;
using KendiUygulamam.Models;
using KendiUygulamam.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace KendiUygulamam.Controllers;

public class BorrowController : Controller
{
    private readonly ApplicationDbContext _context;

    public BorrowController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var borrows = await _context.Borrows
            .Include(x => x.Book)
            .Include(x => x.Member)
            .OrderByDescending(x => x.BorrowDate)
            .ToListAsync();

        return View(borrows);
    }

    public async Task<IActionResult> Create()
    {
        var vm = new BorrowCreateViewModel
        {
            Books = await _context.Books
                .Where(x => x.Stock > 0 && x.IsActive)
                .OrderBy(x => x.BookName)
                .Select(x => new SelectListItem
                {
                    Value = x.Id.ToString(),
                    Text = $"{x.BookName} (Stok: {x.Stock})"
                })
                .ToListAsync(),

            Members = await _context.Members
                .Where(x => x.IsActive)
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

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(BorrowCreateViewModel vm)
    {
        if (!ModelState.IsValid)
        {
            vm.Books = await _context.Books
                .Where(x => x.Stock > 0 && x.IsActive)
                .OrderBy(x => x.BookName)
                .Select(x => new SelectListItem
                {
                    Value = x.Id.ToString(),
                    Text = $"{x.BookName} (Stok: {x.Stock})"
                })
                .ToListAsync();

            vm.Members = await _context.Members
                .Where(x => x.IsActive)
                .OrderBy(x => x.Name)
                .ThenBy(x => x.Surname)
                .Select(x => new SelectListItem
                {
                    Value = x.Id.ToString(),
                    Text = x.Name + " " + x.Surname
                })
                .ToListAsync();

            return View(vm);
        }

        var book = await _context.Books.FirstOrDefaultAsync(x => x.Id == vm.BookId);
        if (book == null)
        {
            TempData["Error"] = "Kitap bulunamadı.";
            return RedirectToAction(nameof(Index));
        }

        if (!book.IsActive)
        {
            TempData["Error"] = "Pasif durumdaki kitap ödünç verilemez.";
            return RedirectToAction(nameof(Index));
        }

        if (book.Stock <= 0)
        {
            TempData["Error"] = "Bu kitap stokta yok.";
            return RedirectToAction(nameof(Index));
        }

        var member = await _context.Members.FirstOrDefaultAsync(x => x.Id == vm.MemberId);
        if (member == null)
        {
            TempData["Error"] = "Üye bulunamadı.";
            return RedirectToAction(nameof(Index));
        }

        if (!member.IsActive)
        {
            TempData["Error"] = "Pasif durumdaki üyeye kitap verilemez.";
            return RedirectToAction(nameof(Index));
        }

        var borrow = new Borrow
        {
            BookId = vm.BookId,
            MemberId = vm.MemberId,
            BorrowDate = DateTime.Now,
            IsReturned = false
        };

        book.Stock -= 1;

        _context.Borrows.Add(borrow);

        _context.BookHistories.Add(new BookHistory
        {
            BookId = vm.BookId,
            MemberId = vm.MemberId,
            TransactionType = "Borrowed",
            BorrowDate = borrow.BorrowDate,
            ReturnDate = null,
            CreatedAt = DateTime.Now
        });

        await _context.SaveChangesAsync();

        TempData["Success"] = "Kitap başarıyla ödünç verildi.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Return(int id)
    {
        var borrow = await _context.Borrows
            .Include(x => x.Book)
            .Include(x => x.Member)
            .FirstOrDefaultAsync(x => x.Id == id);

        if (borrow == null)
            return NotFound();

        if (borrow.IsReturned)
        {
            TempData["Error"] = "Bu kayıt zaten iade edilmiş.";
            return RedirectToAction(nameof(Index));
        }

        return View(borrow);
    }

    [HttpPost, ActionName("Return")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ReturnConfirmed(int id)
    {
        var borrow = await _context.Borrows
            .Include(x => x.Book)
            .FirstOrDefaultAsync(x => x.Id == id);

        if (borrow == null)
            return NotFound();

        if (borrow.IsReturned)
        {
            TempData["Error"] = "Bu kayıt zaten iade edilmiş.";
            return RedirectToAction(nameof(Index));
        }

        borrow.IsReturned = true;
        borrow.ReturnDate = DateTime.Now;

        if (borrow.Book != null)
        {
            borrow.Book.Stock += 1;
        }

        _context.BookHistories.Add(new BookHistory
        {
            BookId = borrow.BookId,
            MemberId = borrow.MemberId,
            TransactionType = "Returned",
            BorrowDate = borrow.BorrowDate,
            ReturnDate = borrow.ReturnDate,
            CreatedAt = DateTime.Now
        });

        await _context.SaveChangesAsync();

        TempData["Success"] = "Kitap başarıyla iade alındı.";
        return RedirectToAction(nameof(Index));
    }
}