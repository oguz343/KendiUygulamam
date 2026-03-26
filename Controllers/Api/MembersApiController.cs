using KendiUygulamam.Data;
using KendiUygulamam.Dtos.Members;
using KendiUygulamam.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KendiUygulamam.Controllers.Api;

[ApiController]
[Route("api/[controller]")]
public class MembersApiController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public MembersApiController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<MemberListDto>>> GetAll([FromQuery] string? searchTerm)
    {
        var query = _context.Members.AsQueryable();

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            query = query.Where(x =>
                x.Name.Contains(searchTerm) ||
                x.Surname.Contains(searchTerm) ||
                x.TC.Contains(searchTerm) ||
                x.SchoolNumber.Contains(searchTerm) ||
                x.Class.Contains(searchTerm));
        }

        var members = await query
            .OrderBy(x => x.Name)
            .ThenBy(x => x.Surname)
            .Select(x => new MemberListDto
            {
                Id = x.Id,
                Name = x.Name,
                Surname = x.Surname,
                FullName = x.Name + " " + x.Surname,
                SchoolNumber = x.SchoolNumber,
                PhoneNumber = x.PhoneNumber,
                Class = x.Class,
                IsActive = x.IsActive
            })
            .ToListAsync();

        return Ok(members);
    }

    [HttpGet("active")]
    public async Task<ActionResult<IEnumerable<MemberListDto>>> GetActive()
    {
        var members = await _context.Members
            .Where(x => x.IsActive)
            .OrderBy(x => x.Name)
            .ThenBy(x => x.Surname)
            .Select(x => new MemberListDto
            {
                Id = x.Id,
                Name = x.Name,
                Surname = x.Surname,
                FullName = x.Name + " " + x.Surname,
                SchoolNumber = x.SchoolNumber,
                PhoneNumber = x.PhoneNumber,
                Class = x.Class,
                IsActive = x.IsActive
            })
            .ToListAsync();

        return Ok(members);
    }

    [HttpGet("passive")]
    public async Task<ActionResult<IEnumerable<MemberListDto>>> GetPassive()
    {
        var members = await _context.Members
            .Where(x => !x.IsActive)
            .OrderBy(x => x.Name)
            .ThenBy(x => x.Surname)
            .Select(x => new MemberListDto
            {
                Id = x.Id,
                Name = x.Name,
                Surname = x.Surname,
                FullName = x.Name + " " + x.Surname,
                SchoolNumber = x.SchoolNumber,
                PhoneNumber = x.PhoneNumber,
                Class = x.Class,
                IsActive = x.IsActive
            })
            .ToListAsync();

        return Ok(members);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<MemberDetailDto>> GetById(int id)
    {
        var member = await _context.Members
            .Where(x => x.Id == id)
            .Select(x => new MemberDetailDto
            {
                Id = x.Id,
                Name = x.Name,
                Surname = x.Surname,
                FullName = x.Name + " " + x.Surname,
                TC = x.TC,
                SchoolNumber = x.SchoolNumber,
                PhoneNumber = x.PhoneNumber,
                Class = x.Class,
                IsActive = x.IsActive
            })
            .FirstOrDefaultAsync();

        if (member == null)
            return NotFound(new { message = "Üye bulunamadı." });

        return Ok(member);
    }

    [HttpPost]
    public async Task<ActionResult<MemberDetailDto>> Create(CreateMemberDto dto)
    {
        bool tcExists = await _context.Members.AnyAsync(x => x.TC == dto.TC);
        if (tcExists)
            return BadRequest(new { message = "Bu TC zaten kayıtlı." });

        bool schoolNumberExists = await _context.Members.AnyAsync(x => x.SchoolNumber == dto.SchoolNumber);
        if (schoolNumberExists)
            return BadRequest(new { message = "Bu okul numarası zaten kayıtlı." });

        var member = new Member
        {
            Name = dto.Name.Trim(),
            Surname = dto.Surname.Trim(),
            TC = dto.TC.Trim(),
            SchoolNumber = dto.SchoolNumber.Trim(),
            PhoneNumber = dto.PhoneNumber.Trim(),
            Class = dto.Class.Trim(),
            IsActive = true
        };

        _context.Members.Add(member);
        await _context.SaveChangesAsync();

        var result = new MemberDetailDto
        {
            Id = member.Id,
            Name = member.Name,
            Surname = member.Surname,
            FullName = member.FullName,
            TC = member.TC,
            SchoolNumber = member.SchoolNumber,
            PhoneNumber = member.PhoneNumber,
            Class = member.Class,
            IsActive = member.IsActive
        };

        return CreatedAtAction(nameof(GetById), new { id = member.Id }, result);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<MemberDetailDto>> Update(int id, UpdateMemberDto dto)
    {
        var member = await _context.Members.FirstOrDefaultAsync(x => x.Id == id);
        if (member == null)
            return NotFound(new { message = "Üye bulunamadı." });

        bool tcExists = await _context.Members.AnyAsync(x => x.Id != id && x.TC == dto.TC);
        if (tcExists)
            return BadRequest(new { message = "Bu TC başka bir üyede kayıtlı." });

        bool schoolNumberExists = await _context.Members.AnyAsync(x => x.Id != id && x.SchoolNumber == dto.SchoolNumber);
        if (schoolNumberExists)
            return BadRequest(new { message = "Bu okul numarası başka bir üyede kayıtlı." });

        member.Name = dto.Name.Trim();
        member.Surname = dto.Surname.Trim();
        member.TC = dto.TC.Trim();
        member.SchoolNumber = dto.SchoolNumber.Trim();
        member.PhoneNumber = dto.PhoneNumber.Trim();
        member.Class = dto.Class.Trim();
        member.IsActive = dto.IsActive;

        await _context.SaveChangesAsync();

        var result = new MemberDetailDto
        {
            Id = member.Id,
            Name = member.Name,
            Surname = member.Surname,
            FullName = member.FullName,
            TC = member.TC,
            SchoolNumber = member.SchoolNumber,
            PhoneNumber = member.PhoneNumber,
            Class = member.Class,
            IsActive = member.IsActive
        };

        return Ok(result);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var member = await _context.Members
            .Include(x => x.Borrows)
            .FirstOrDefaultAsync(x => x.Id == id);

        if (member == null)
            return NotFound(new { message = "Üye bulunamadı." });

        bool hasActiveBorrow = member.Borrows.Any(x => !x.IsReturned);
        if (hasActiveBorrow)
            return BadRequest(new { message = "Üyenin aktif ödünçte kitabı olduğu için pasife alınamaz." });

        member.IsActive = false;
        await _context.SaveChangesAsync();

        return Ok(new { message = "Üye başarıyla pasife alındı." });
    }

    [HttpPost("{id:int}/activate")]
    public async Task<IActionResult> Activate(int id)
    {
        var member = await _context.Members.FirstOrDefaultAsync(x => x.Id == id);

        if (member == null)
            return NotFound(new { message = "Üye bulunamadı." });

        member.IsActive = true;
        await _context.SaveChangesAsync();

        return Ok(new { message = "Üye tekrar aktif hale getirildi." });
    }
}