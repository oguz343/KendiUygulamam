using KendiUygulamam.Data;
using KendiUygulamam.Dtos.Authors;
using KendiUygulamam.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KendiUygulamam.Controllers.Api;

[ApiController]
[Route("api/[controller]")]
public class AuthorsApiController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public AuthorsApiController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<AuthorListDto>>> GetAll([FromQuery] string? searchTerm)
    {
        var query = _context.Authors.AsQueryable();

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            query = query.Where(x =>
                x.Name.Contains(searchTerm) ||
                x.Surname.Contains(searchTerm));
        }

        var authors = await query
            .OrderBy(x => x.Name)
            .ThenBy(x => x.Surname)
            .Select(x => new AuthorListDto
            {
                Id = x.Id,
                Name = x.Name,
                Surname = x.Surname,
                FullName = x.Name + " " + x.Surname,
                IsActive = x.IsActive
            })
            .ToListAsync();

        return Ok(authors);
    }

    [HttpGet("active")]
    public async Task<ActionResult<IEnumerable<AuthorListDto>>> GetActive([FromQuery] string? searchTerm)
    {
        var query = _context.Authors
            .Where(x => x.IsActive)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            query = query.Where(x =>
                x.Name.Contains(searchTerm) ||
                x.Surname.Contains(searchTerm));
        }

        var authors = await query
            .OrderBy(x => x.Name)
            .ThenBy(x => x.Surname)
            .Select(x => new AuthorListDto
            {
                Id = x.Id,
                Name = x.Name,
                Surname = x.Surname,
                FullName = x.Name + " " + x.Surname,
                IsActive = x.IsActive
            })
            .ToListAsync();

        return Ok(authors);
    }

    [HttpGet("passive")]
    public async Task<ActionResult<IEnumerable<AuthorListDto>>> GetPassive()
    {
        var authors = await _context.Authors
            .Where(x => !x.IsActive)
            .OrderBy(x => x.Name)
            .ThenBy(x => x.Surname)
            .Select(x => new AuthorListDto
            {
                Id = x.Id,
                Name = x.Name,
                Surname = x.Surname,
                FullName = x.Name + " " + x.Surname,
                IsActive = x.IsActive
            })
            .ToListAsync();

        return Ok(authors);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<AuthorDetailDto>> GetById(int id)
    {
        var author = await _context.Authors
            .Where(x => x.Id == id)
            .Select(x => new AuthorDetailDto
            {
                Id = x.Id,
                Name = x.Name,
                Surname = x.Surname,
                FullName = x.Name + " " + x.Surname,
                IsActive = x.IsActive
            })
            .FirstOrDefaultAsync();

        if (author == null)
            return NotFound(new { message = "Yazar bulunamadı." });

        return Ok(author);
    }

    [HttpPost]
    public async Task<ActionResult<AuthorDetailDto>> Create(CreateAuthorDto dto)
    {
        bool exists = await _context.Authors.AnyAsync(x =>
            x.Name == dto.Name.Trim() &&
            x.Surname == dto.Surname.Trim());

        if (exists)
            return BadRequest(new { message = "Bu yazar zaten kayıtlı." });

        var author = new Author
        {
            Name = dto.Name.Trim(),
            Surname = dto.Surname.Trim(),
            IsActive = true
        };

        _context.Authors.Add(author);
        await _context.SaveChangesAsync();

        var result = new AuthorDetailDto
        {
            Id = author.Id,
            Name = author.Name,
            Surname = author.Surname,
            FullName = author.FullName,
            IsActive = author.IsActive
        };

        return CreatedAtAction(nameof(GetById), new { id = author.Id }, result);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<AuthorDetailDto>> Update(int id, UpdateAuthorDto dto)
    {
        var author = await _context.Authors.FirstOrDefaultAsync(x => x.Id == id);
        if (author == null)
            return NotFound(new { message = "Yazar bulunamadı." });

        bool exists = await _context.Authors.AnyAsync(x =>
            x.Id != id &&
            x.Name == dto.Name.Trim() &&
            x.Surname == dto.Surname.Trim());

        if (exists)
            return BadRequest(new { message = "Bu yazar başka bir kayıt olarak zaten mevcut." });

        author.Name = dto.Name.Trim();
        author.Surname = dto.Surname.Trim();
        author.IsActive = dto.IsActive;

        await _context.SaveChangesAsync();

        var result = new AuthorDetailDto
        {
            Id = author.Id,
            Name = author.Name,
            Surname = author.Surname,
            FullName = author.FullName,
            IsActive = author.IsActive
        };

        return Ok(result);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var author = await _context.Authors
            .Include(x => x.Books)
            .FirstOrDefaultAsync(x => x.Id == id);

        if (author == null)
            return NotFound(new { message = "Yazar bulunamadı." });

        bool hasActiveBooks = author.Books.Any(x => x.IsActive);
        if (hasActiveBooks)
            return BadRequest(new { message = "Bu yazara ait aktif kitaplar olduğu için pasife alınamaz." });

        author.IsActive = false;
        await _context.SaveChangesAsync();

        return Ok(new { message = "Yazar başarıyla pasife alındı." });
    }

    [HttpPost("{id:int}/activate")]
    public async Task<IActionResult> Activate(int id)
    {
        var author = await _context.Authors.FirstOrDefaultAsync(x => x.Id == id);

        if (author == null)
            return NotFound(new { message = "Yazar bulunamadı." });

        author.IsActive = true;
        await _context.SaveChangesAsync();

        return Ok(new { message = "Yazar tekrar aktif hale getirildi." });
    }
}