using KendiUygulamam.Data;
using KendiUygulamam.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KendiUygulamam.Controllers;

public class HomeController : Controller
{
    private readonly ApplicationDbContext _context;

    public HomeController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var now = DateTime.Now;
        var startMonth = new DateTime(now.Year, now.Month, 1);

        var categoryData = await _context.Categories
            .Select(c => new
            {
                c.CategoryName,
                Count = c.Books.Count
            }).ToListAsync();

        var monthlyBorrows = await _context.Borrows
            .Where(x => x.BorrowDate.Year == now.Year)
            .GroupBy(x => x.BorrowDate.Month)
            .Select(g => new
            {
                Month = g.Key,
                Count = g.Count()
            }).OrderBy(x => x.Month)
            .ToListAsync();

        var topBooks = await _context.BookHistories
            .Where(x => x.TransactionType == "Borrowed")
            .GroupBy(x => x.Book!.BookName)
            .Select(g => new
            {
                BookName = g.Key,
                Count = g.Count()
            })
            .OrderByDescending(x => x.Count)
            .Take(5)
            .ToListAsync();

        var activeMembers = await _context.BookHistories
            .Where(x => x.TransactionType == "Borrowed")
            .GroupBy(x => x.Member!.Name + " " + x.Member!.Surname)
            .Select(g => new
            {
                MemberName = g.Key,
                Count = g.Count()
            })
            .OrderByDescending(x => x.Count)
            .Take(5)
            .ToListAsync();

        var vm = new DashboardViewModel
        {
            TotalBooks = await _context.Books.CountAsync(),
            TotalMembers = await _context.Members.CountAsync(),
            TotalCategories = await _context.Categories.CountAsync(),
            TotalAuthors = await _context.Authors.CountAsync(),
            BorrowedBooks = await _context.Borrows.CountAsync(x => !x.IsReturned),
            ReturnedBooks = await _context.Borrows.CountAsync(x => x.IsReturned),
            InStockBooks = await _context.Books.SumAsync(x => x.Stock),

            CategoryLabels = categoryData.Select(x => x.CategoryName).ToList(),
            CategoryBookCounts = categoryData.Select(x => x.Count).ToList(),

            MonthlyBorrowLabels = monthlyBorrows.Select(x => System.Globalization.CultureInfo
                .GetCultureInfo("tr-TR").DateTimeFormat.GetMonthName(x.Month)).ToList(),
            MonthlyBorrowCounts = monthlyBorrows.Select(x => x.Count).ToList(),

            TopBookLabels = topBooks.Select(x => x.BookName).ToList(),
            TopBookCounts = topBooks.Select(x => x.Count).ToList(),

            ActiveMemberLabels = activeMembers.Select(x => x.MemberName).ToList(),
            ActiveMemberCounts = activeMembers.Select(x => x.Count).ToList()
        };

        return View(vm);
    }

    public IActionResult Error()
    {
        return View();
    }
}