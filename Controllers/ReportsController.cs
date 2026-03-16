using KendiUygulamam.Data;
using KendiUygulamam.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KendiUygulamam.Controllers;

public class ReportsController : Controller
{
    private readonly ApplicationDbContext _context;

    public ReportsController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var topBorrowedBooks = await _context.BookHistories
            .Where(x => x.TransactionType == "Borrowed")
            .GroupBy(x => x.Book!.BookName)
            .Select(g => new BookBorrowReportItem
            {
                BookName = g.Key,
                BorrowCount = g.Count()
            })
            .OrderByDescending(x => x.BorrowCount)
            .Take(10)
            .ToListAsync();

        var mostActiveMembers = await _context.BookHistories
            .Where(x => x.TransactionType == "Borrowed")
            .GroupBy(x => x.Member!.Name + " " + x.Member!.Surname)
            .Select(g => new MemberActivityReportItem
            {
                MemberName = g.Key,
                BorrowCount = g.Count()
            })
            .OrderByDescending(x => x.BorrowCount)
            .Take(10)
            .ToListAsync();

        var categoryBookCounts = await _context.Categories
            .Select(x => new CategoryBookReportItem
            {
                CategoryName = x.CategoryName,
                BookCount = x.Books.Count
            })
            .OrderByDescending(x => x.BookCount)
            .ToListAsync();

        var monthlyBorrowRaw = await _context.Borrows
            .GroupBy(x => new { x.BorrowDate.Year, x.BorrowDate.Month })
            .Select(g => new
            {
                g.Key.Year,
                g.Key.Month,
                Count = g.Count()
            })
            .OrderBy(x => x.Year)
            .ThenBy(x => x.Month)
            .ToListAsync();

        var monthlyBorrows = monthlyBorrowRaw
            .Select(x => new MonthlyBorrowReportItem
            {
                Month = $"{x.Year}-{x.Month:D2}",
                Count = x.Count
            })
            .ToList();

        var vm = new ReportViewModel
        {
            TopBorrowedBooks = topBorrowedBooks,
            MostActiveMembers = mostActiveMembers,
            CategoryBookCounts = categoryBookCounts,
            MonthlyBorrows = monthlyBorrows
        };

        return View(vm);
    }
}