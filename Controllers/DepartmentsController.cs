using CompanyManagementSystem.DTOs;
using CompanyManagementSystem.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CompanyManagementSystem.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class DepartmentsController : ControllerBase
{
    private readonly CompanyContext _context;

    public DepartmentsController(CompanyContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<DepartmentDto>>> GetAll()
    {
        var departments = await _context.Departments
            .AsNoTracking()
            .Select(d => new DepartmentDto
            {
                Id = d.Id,
                Name = d.Name,
                Description = d.Description
            })
            .ToListAsync();

        return Ok(departments);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<DepartmentDto>> GetById(int id)
    {
        var department = await _context.Departments
            .AsNoTracking()
            .Where(d => d.Id == id)
            .Select(d => new DepartmentDto
            {
                Id = d.Id,
                Name = d.Name,
                Description = d.Description
            })
            .FirstOrDefaultAsync();

        if (department is null)
        {
            return NotFound(new { message = $"Department with ID {id} was not found." });
        }

        return Ok(department);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<DepartmentDto>> Create([FromBody] DepartmentRequestDto request)
    {
        var department = new Department
        {
            Name = request.Name.Trim(),
            Description = request.Description?.Trim()
        };

        _context.Departments.Add(department);
        await _context.SaveChangesAsync();

        var dto = ToDto(department);
        return CreatedAtAction(nameof(GetById), new { id = department.Id }, dto);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<DepartmentDto>> Update(int id, [FromBody] DepartmentRequestDto request)
    {
        var department = await _context.Departments.FindAsync(id);
        if (department is null)
        {
            return NotFound(new { message = $"Department with ID {id} was not found." });
        }

        department.Name = request.Name.Trim();
        department.Description = request.Description?.Trim();

        await _context.SaveChangesAsync();

        return Ok(ToDto(department));
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        var department = await _context.Departments.FindAsync(id);
        if (department is null)
        {
            return NotFound(new { message = $"Department with ID {id} was not found." });
        }

        var hasEmployees = await _context.Employees.AnyAsync(e => e.DepartmentId == id);
        if (hasEmployees)
        {
            return BadRequest(new { message = "Cannot delete a department that still has employees." });
        }

        _context.Departments.Remove(department);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private static DepartmentDto ToDto(Department department) => new()
    {
        Id = department.Id,
        Name = department.Name,
        Description = department.Description
    };
}
