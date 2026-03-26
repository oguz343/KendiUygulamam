using KendiUygulamam.Data;
using KendiUygulamam.Dtos.Categories;
using KendiUygulamam.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KendiUygulamam.Controllers.Api;

[ApiController]
[Route("api/[controller]")]
public class CategoriesApiController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public CategoriesApiController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<CategoryListDto>>> GetAll([FromQuery] string? searchTerm)
    {
        var query = _context.Categories.AsQueryable();

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            query = query.Where(x => x.CategoryName.Contains(searchTerm));
        }

        var categories = await query
            .OrderBy(x => x.CategoryName)
            .Select(x => new CategoryListDto
            {
                Id = x.Id,
                CategoryName = x.CategoryName,
                IsActive = x.IsActive
            })
            .ToListAsync();

        return Ok(categories);
    }

    [HttpGet("active")]
    public async Task<ActionResult<IEnumerable<CategoryListDto>>> GetActive([FromQuery] string? searchTerm)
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
            .Select(x => new CategoryListDto
            {
                Id = x.Id,
                CategoryName = x.CategoryName,
                IsActive = x.IsActive
            })
            .ToListAsync();

        return Ok(categories);
    }

    [HttpGet("passive")]
    public async Task<ActionResult<IEnumerable<CategoryListDto>>> GetPassive()
    {
        var categories = await _context.Categories
            .Where(x => !x.IsActive)
            .OrderBy(x => x.CategoryName)
            .Select(x => new CategoryListDto
            {
                Id = x.Id,
                CategoryName = x.CategoryName,
                IsActive = x.IsActive
            })
            .ToListAsync();

        return Ok(categories);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<CategoryDetailDto>> GetById(int id)
    {
        var category = await _context.Categories
            .Where(x => x.Id == id)
            .Select(x => new CategoryDetailDto
            {
                Id = x.Id,
                CategoryName = x.CategoryName,
                IsActive = x.IsActive
            })
            .FirstOrDefaultAsync();

        if (category == null)
            return NotFound(new { message = "Kategori bulunamadı." });

        return Ok(category);
    }

    [HttpPost]
    public async Task<ActionResult<CategoryDetailDto>> Create(CreateCategoryDto dto)
    {
        bool exists = await _context.Categories.AnyAsync(x => x.CategoryName == dto.CategoryName.Trim());
        if (exists)
            return BadRequest(new { message = "Bu kategori zaten kayıtlı." });

        var category = new Category
        {
            CategoryName = dto.CategoryName.Trim(),
            IsActive = true
        };

        _context.Categories.Add(category);
        await _context.SaveChangesAsync();

        var result = new CategoryDetailDto
        {
            Id = category.Id,
            CategoryName = category.CategoryName,
            IsActive = category.IsActive
        };

        return CreatedAtAction(nameof(GetById), new { id = category.Id }, result);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<CategoryDetailDto>> Update(int id, UpdateCategoryDto dto)
    {
        var category = await _context.Categories.FirstOrDefaultAsync(x => x.Id == id);
        if (category == null)
            return NotFound(new { message = "Kategori bulunamadı." });

        bool exists = await _context.Categories.AnyAsync(x =>
            x.Id != id &&
            x.CategoryName == dto.CategoryName.Trim());

        if (exists)
            return BadRequest(new { message = "Bu kategori başka bir kayıt olarak zaten mevcut." });

        category.CategoryName = dto.CategoryName.Trim();
        category.IsActive = dto.IsActive;

        await _context.SaveChangesAsync();

        var result = new CategoryDetailDto
        {
            Id = category.Id,
            CategoryName = category.CategoryName,
            IsActive = category.IsActive
        };

        return Ok(result);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var category = await _context.Categories
            .Include(x => x.Books)
            .FirstOrDefaultAsync(x => x.Id == id);

        if (category == null)
            return NotFound(new { message = "Kategori bulunamadı." });

        bool hasActiveBooks = category.Books.Any(x => x.IsActive);
        if (hasActiveBooks)
            return BadRequest(new { message = "Bu kategoriye ait aktif kitaplar olduğu için pasife alınamaz." });

        category.IsActive = false;
        await _context.SaveChangesAsync();

        return Ok(new { message = "Kategori başarıyla pasife alındı." });
    }

    [HttpPost("{id:int}/activate")]
    public async Task<IActionResult> Activate(int id)
    {
        var category = await _context.Categories.FirstOrDefaultAsync(x => x.Id == id);

        if (category == null)
            return NotFound(new { message = "Kategori bulunamadı." });

        category.IsActive = true;
        await _context.SaveChangesAsync();

        return Ok(new { message = "Kategori tekrar aktif hale getirildi." });
    }
}