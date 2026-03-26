using KendiUygulamam.Data;
using KendiUygulamam.Dtos.Books;
using KendiUygulamam.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KendiUygulamam.Controllers.Api;

[ApiController]
[Route("api/[controller]")]
public class BooksApiController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public BooksApiController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<BookListDto>>> GetAll(
        [FromQuery] string? searchTerm,
        [FromQuery] int? categoryId,
        [FromQuery] int? authorId)
    {
        var query = _context.Books
            .Include(x => x.Category)
            .Include(x => x.Author)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            query = query.Where(x => x.BookName.Contains(searchTerm));
        }

        if (categoryId.HasValue && categoryId.Value > 0)
        {
            query = query.Where(x => x.CategoryId == categoryId.Value);
        }

        if (authorId.HasValue && authorId.Value > 0)
        {
            query = query.Where(x => x.AuthorId == authorId.Value);
        }

        var books = await query
            .OrderBy(x => x.BookName)
            .Select(x => new BookListDto
            {
                Id = x.Id,
                BookName = x.BookName,
                Stock = x.Stock,
                CategoryId = x.CategoryId,
                CategoryName = x.Category != null ? x.Category.CategoryName : string.Empty,
                AuthorId = x.AuthorId,
                AuthorFullName = x.Author != null ? x.Author.Name + " " + x.Author.Surname : string.Empty,
                IsActive = x.IsActive
            })
            .ToListAsync();

        return Ok(books);
    }

    [HttpGet("active")]
public async Task<ActionResult<IEnumerable<BookListDto>>> GetActive(
    [FromQuery] string? searchTerm,
    [FromQuery] int? categoryId,
    [FromQuery] int? authorId)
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

    if (categoryId.HasValue && categoryId.Value > 0)
    {
        query = query.Where(x => x.CategoryId == categoryId.Value);
    }

    if (authorId.HasValue && authorId.Value > 0)
    {
        query = query.Where(x => x.AuthorId == authorId.Value);
    }

    var books = await query
        .OrderBy(x => x.BookName)
        .Select(x => new BookListDto
        {
            Id = x.Id,
            BookName = x.BookName,
            Stock = x.Stock,
            CategoryId = x.CategoryId,
            CategoryName = x.Category != null ? x.Category.CategoryName : string.Empty,
            AuthorId = x.AuthorId,
            AuthorFullName = x.Author != null ? x.Author.Name + " " + x.Author.Surname : string.Empty,
            IsActive = x.IsActive
        })
        .ToListAsync();

    return Ok(books);
}

    [HttpGet("passive")]
    public async Task<ActionResult<IEnumerable<BookListDto>>> GetPassive()
    {
        var books = await _context.Books
            .Include(x => x.Category)
            .Include(x => x.Author)
            .Where(x => !x.IsActive)
            .OrderBy(x => x.BookName)
            .Select(x => new BookListDto
            {
                Id = x.Id,
                BookName = x.BookName,
                Stock = x.Stock,
                CategoryId = x.CategoryId,
                CategoryName = x.Category != null ? x.Category.CategoryName : string.Empty,
                AuthorId = x.AuthorId,
                AuthorFullName = x.Author != null ? x.Author.Name + " " + x.Author.Surname : string.Empty,
                IsActive = x.IsActive
            })
            .ToListAsync();

        return Ok(books);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<BookDetailDto>> GetById(int id)
    {
        var book = await _context.Books
            .Include(x => x.Category)
            .Include(x => x.Author)
            .Where(x => x.Id == id)
            .Select(x => new BookDetailDto
            {
                Id = x.Id,
                BookName = x.BookName,
                Stock = x.Stock,
                CategoryId = x.CategoryId,
                CategoryName = x.Category != null ? x.Category.CategoryName : string.Empty,
                AuthorId = x.AuthorId,
                AuthorFullName = x.Author != null ? x.Author.Name + " " + x.Author.Surname : string.Empty,
                IsActive = x.IsActive
            })
            .FirstOrDefaultAsync();

        if (book == null)
            return NotFound(new { message = "Kitap bulunamadı." });

        return Ok(book);
    }

    [HttpPost]
    public async Task<ActionResult<BookDetailDto>> Create(CreateBookDto dto)
    {
        var categoryExists = await _context.Categories
            .AnyAsync(x => x.Id == dto.CategoryId && x.IsActive);

        if (!categoryExists)
            return BadRequest(new { message = "Geçerli bir aktif kategori seçilmelidir." });

        var authorExists = await _context.Authors
            .AnyAsync(x => x.Id == dto.AuthorId && x.IsActive);

        if (!authorExists)
            return BadRequest(new { message = "Geçerli bir aktif yazar seçilmelidir." });

        var book = new Book
        {
            BookName = dto.BookName.Trim(),
            Stock = dto.Stock,
            CategoryId = dto.CategoryId,
            AuthorId = dto.AuthorId,
            IsActive = true
        };

        _context.Books.Add(book);
        await _context.SaveChangesAsync();

        var result = await _context.Books
            .Include(x => x.Category)
            .Include(x => x.Author)
            .Where(x => x.Id == book.Id)
            .Select(x => new BookDetailDto
            {
                Id = x.Id,
                BookName = x.BookName,
                Stock = x.Stock,
                CategoryId = x.CategoryId,
                CategoryName = x.Category != null ? x.Category.CategoryName : string.Empty,
                AuthorId = x.AuthorId,
                AuthorFullName = x.Author != null ? x.Author.Name + " " + x.Author.Surname : string.Empty,
                IsActive = x.IsActive
            })
            .FirstAsync();

        return CreatedAtAction(nameof(GetById), new { id = book.Id }, result);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<BookDetailDto>> Update(int id, UpdateBookDto dto)
    {
        var book = await _context.Books.FirstOrDefaultAsync(x => x.Id == id);
        if (book == null)
            return NotFound(new { message = "Kitap bulunamadı." });

        var categoryExists = await _context.Categories
            .AnyAsync(x => x.Id == dto.CategoryId && x.IsActive);

        if (!categoryExists)
            return BadRequest(new { message = "Geçerli bir aktif kategori seçilmelidir." });

        var authorExists = await _context.Authors
            .AnyAsync(x => x.Id == dto.AuthorId && x.IsActive);

        if (!authorExists)
            return BadRequest(new { message = "Geçerli bir aktif yazar seçilmelidir." });

        book.BookName = dto.BookName.Trim();
        book.Stock = dto.Stock;
        book.CategoryId = dto.CategoryId;
        book.AuthorId = dto.AuthorId;
        book.IsActive = dto.IsActive;

        await _context.SaveChangesAsync();

        var result = await _context.Books
            .Include(x => x.Category)
            .Include(x => x.Author)
            .Where(x => x.Id == id)
            .Select(x => new BookDetailDto
            {
                Id = x.Id,
                BookName = x.BookName,
                Stock = x.Stock,
                CategoryId = x.CategoryId,
                CategoryName = x.Category != null ? x.Category.CategoryName : string.Empty,
                AuthorId = x.AuthorId,
                AuthorFullName = x.Author != null ? x.Author.Name + " " + x.Author.Surname : string.Empty,
                IsActive = x.IsActive
            })
            .FirstAsync();

        return Ok(result);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var book = await _context.Books
            .Include(x => x.Borrows)
            .FirstOrDefaultAsync(x => x.Id == id);

        if (book == null)
            return NotFound(new { message = "Kitap bulunamadı." });

        bool hasActiveBorrow = book.Borrows.Any(x => !x.IsReturned);
        if (hasActiveBorrow)
            return BadRequest(new { message = "Bu kitap şu anda ödünçte olduğu için pasife alınamaz." });

        book.IsActive = false;
        await _context.SaveChangesAsync();

        return Ok(new { message = "Kitap başarıyla pasife alındı." });
    }

    [HttpPost("{id:int}/activate")]
    public async Task<IActionResult> Activate(int id)
    {
        var book = await _context.Books.FirstOrDefaultAsync(x => x.Id == id);

        if (book == null)
            return NotFound(new { message = "Kitap bulunamadı." });

        book.IsActive = true;
        await _context.SaveChangesAsync();

        return Ok(new { message = "Kitap tekrar aktif hale getirildi." });
    }

    [HttpGet("lookups/categories")]
    public async Task<ActionResult<IEnumerable<LookupDto>>> GetCategories()
    {
        var categories = await _context.Categories
            .Where(x => x.IsActive)
            .OrderBy(x => x.CategoryName)
            .Select(x => new LookupDto
            {
                Id = x.Id,
                Name = x.CategoryName
            })
            .ToListAsync();

        return Ok(categories);
    }

    [HttpGet("lookups/authors")]
    public async Task<ActionResult<IEnumerable<LookupDto>>> GetAuthors()
    {
        var authors = await _context.Authors
            .Where(x => x.IsActive)
            .OrderBy(x => x.Name)
            .ThenBy(x => x.Surname)
            .Select(x => new LookupDto
            {
                Id = x.Id,
                Name = x.Name + " " + x.Surname
            })
            .ToListAsync();

        return Ok(authors);
    }
}