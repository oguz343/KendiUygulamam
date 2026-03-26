using KendiUygulamam.Data;
using KendiUygulamam.Dtos.Borrows;
using KendiUygulamam.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KendiUygulamam.Controllers.Api;

[ApiController]
[Route("api/[controller]")]
public class BorrowsApiController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public BorrowsApiController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<BorrowListDto>>> GetAll([FromQuery] string? searchTerm)
    {
        var query = _context.Borrows
            .Include(x => x.Book)
            .Include(x => x.Member)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            query = query.Where(x =>
                (x.Book != null && x.Book.BookName.Contains(searchTerm)) ||
                (x.Member != null && (x.Member.Name + " " + x.Member.Surname).Contains(searchTerm)) ||
                (x.Member != null && x.Member.SchoolNumber.Contains(searchTerm)) ||
                (x.Member != null && x.Member.Class.Contains(searchTerm)));
        }

        var borrows = await query
            .OrderByDescending(x => x.BorrowDate)
            .Select(x => new BorrowListDto
            {
                Id = x.Id,
                BookId = x.BookId,
                BookName = x.Book != null ? x.Book.BookName : string.Empty,
                MemberId = x.MemberId,
                MemberFullName = x.Member != null ? x.Member.Name + " " + x.Member.Surname : string.Empty,
                BorrowDate = x.BorrowDate,
                ReturnDate = x.ReturnDate,
                IsReturned = x.IsReturned
            })
            .ToListAsync();

        return Ok(borrows);
    }

    [HttpGet("active")]
    public async Task<ActionResult<IEnumerable<BorrowListDto>>> GetActive([FromQuery] string? searchTerm)
    {
        var query = _context.Borrows
            .Include(x => x.Book)
            .Include(x => x.Member)
            .Where(x => !x.IsReturned)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            query = query.Where(x =>
                (x.Book != null && x.Book.BookName.Contains(searchTerm)) ||
                (x.Member != null && (x.Member.Name + " " + x.Member.Surname).Contains(searchTerm)) ||
                (x.Member != null && x.Member.SchoolNumber.Contains(searchTerm)) ||
                (x.Member != null && x.Member.Class.Contains(searchTerm)));
        }

        var borrows = await query
            .OrderByDescending(x => x.BorrowDate)
            .Select(x => new BorrowListDto
            {
                Id = x.Id,
                BookId = x.BookId,
                BookName = x.Book != null ? x.Book.BookName : string.Empty,
                MemberId = x.MemberId,
                MemberFullName = x.Member != null ? x.Member.Name + " " + x.Member.Surname : string.Empty,
                BorrowDate = x.BorrowDate,
                ReturnDate = x.ReturnDate,
                IsReturned = x.IsReturned
            })
            .ToListAsync();

        return Ok(borrows);
    }

    [HttpGet("returned")]
    public async Task<ActionResult<IEnumerable<BorrowListDto>>> GetReturned([FromQuery] string? searchTerm)
    {
        var query = _context.Borrows
            .Include(x => x.Book)
            .Include(x => x.Member)
            .Where(x => x.IsReturned)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            query = query.Where(x =>
                (x.Book != null && x.Book.BookName.Contains(searchTerm)) ||
                (x.Member != null && (x.Member.Name + " " + x.Member.Surname).Contains(searchTerm)) ||
                (x.Member != null && x.Member.SchoolNumber.Contains(searchTerm)) ||
                (x.Member != null && x.Member.Class.Contains(searchTerm)));
        }

        var borrows = await query
            .OrderByDescending(x => x.BorrowDate)
            .Select(x => new BorrowListDto
            {
                Id = x.Id,
                BookId = x.BookId,
                BookName = x.Book != null ? x.Book.BookName : string.Empty,
                MemberId = x.MemberId,
                MemberFullName = x.Member != null ? x.Member.Name + " " + x.Member.Surname : string.Empty,
                BorrowDate = x.BorrowDate,
                ReturnDate = x.ReturnDate,
                IsReturned = x.IsReturned
            })
            .ToListAsync();

        return Ok(borrows);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<BorrowDetailDto>> GetById(int id)
    {
        var borrow = await _context.Borrows
            .Include(x => x.Book)
            .Include(x => x.Member)
            .Where(x => x.Id == id)
            .Select(x => new BorrowDetailDto
            {
                Id = x.Id,
                BookId = x.BookId,
                BookName = x.Book != null ? x.Book.BookName : string.Empty,
                MemberId = x.MemberId,
                MemberFullName = x.Member != null ? x.Member.Name + " " + x.Member.Surname : string.Empty,
                BorrowDate = x.BorrowDate,
                ReturnDate = x.ReturnDate,
                IsReturned = x.IsReturned
            })
            .FirstOrDefaultAsync();

        if (borrow == null)
            return NotFound(new { message = "Ödünç kaydı bulunamadı." });

        return Ok(borrow);
    }

    [HttpPost]
    public async Task<ActionResult<BorrowDetailDto>> Create(CreateBorrowDto dto)
    {
        var book = await _context.Books.FirstOrDefaultAsync(x => x.Id == dto.BookId);
        if (book == null)
            return NotFound(new { message = "Kitap bulunamadı." });

        if (!book.IsActive)
            return BadRequest(new { message = "Pasif durumdaki kitap ödünç verilemez." });

        if (book.Stock <= 0)
            return BadRequest(new { message = "Bu kitap stokta yok." });

        var member = await _context.Members.FirstOrDefaultAsync(x => x.Id == dto.MemberId);
        if (member == null)
            return NotFound(new { message = "Üye bulunamadı." });

        if (!member.IsActive)
            return BadRequest(new { message = "Pasif durumdaki üyeye kitap verilemez." });

        var borrow = new Borrow
        {
            BookId = dto.BookId,
            MemberId = dto.MemberId,
            BorrowDate = DateTime.Now,
            IsReturned = false
        };

        book.Stock -= 1;

        _context.Borrows.Add(borrow);

        _context.BookHistories.Add(new BookHistory
        {
            BookId = dto.BookId,
            MemberId = dto.MemberId,
            TransactionType = "Borrowed",
            BorrowDate = borrow.BorrowDate,
            ReturnDate = null,
            CreatedAt = DateTime.Now
        });

        await _context.SaveChangesAsync();

        var result = await _context.Borrows
            .Include(x => x.Book)
            .Include(x => x.Member)
            .Where(x => x.Id == borrow.Id)
            .Select(x => new BorrowDetailDto
            {
                Id = x.Id,
                BookId = x.BookId,
                BookName = x.Book != null ? x.Book.BookName : string.Empty,
                MemberId = x.MemberId,
                MemberFullName = x.Member != null ? x.Member.Name + " " + x.Member.Surname : string.Empty,
                BorrowDate = x.BorrowDate,
                ReturnDate = x.ReturnDate,
                IsReturned = x.IsReturned
            })
            .FirstAsync();

        return CreatedAtAction(nameof(GetById), new { id = borrow.Id }, result);
    }

    [HttpPost("{id:int}/return")]
    public async Task<IActionResult> Return(int id, ReturnBorrowDto dto)
    {
        var borrow = await _context.Borrows
            .Include(x => x.Book)
            .FirstOrDefaultAsync(x => x.Id == id);

        if (borrow == null)
            return NotFound(new { message = "Ödünç kaydı bulunamadı." });

        if (borrow.IsReturned)
            return BadRequest(new { message = "Bu kayıt zaten iade edilmiş." });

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

        return Ok(new { message = "Kitap başarıyla iade alındı." });
    }

    [HttpGet("lookups/books")]
    public async Task<ActionResult<IEnumerable<BorrowLookupDto>>> GetAvailableBooks([FromQuery] string? searchTerm)
    {
        var query = _context.Books
            .Where(x => x.IsActive && x.Stock > 0)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            query = query.Where(x => x.BookName.Contains(searchTerm));
        }

        var books = await query
            .OrderBy(x => x.BookName)
            .Select(x => new BorrowLookupDto
            {
                Id = x.Id,
                Name = x.BookName + " (Stok: " + x.Stock + ")"
            })
            .ToListAsync();

        return Ok(books);
    }

    [HttpGet("lookups/members")]
    public async Task<ActionResult<IEnumerable<BorrowLookupDto>>> GetActiveMembers([FromQuery] string? searchTerm)
    {
        var query = _context.Members
            .Where(x => x.IsActive)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            query = query.Where(x =>
                x.Name.Contains(searchTerm) ||
                x.Surname.Contains(searchTerm) ||
                x.SchoolNumber.Contains(searchTerm) ||
                x.Class.Contains(searchTerm));
        }

        var members = await query
            .OrderBy(x => x.Name)
            .ThenBy(x => x.Surname)
            .Select(x => new BorrowLookupDto
            {
                Id = x.Id,
                Name = x.Name + " " + x.Surname + " - " + x.Class
            })
            .ToListAsync();

        return Ok(members);
    }
}