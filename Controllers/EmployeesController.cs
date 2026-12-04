using CompanyManagementSystem.DTOs;
using CompanyManagementSystem.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CompanyManagementSystem.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class EmployeesController : ControllerBase
{
    private readonly CompanyContext _context;

    public EmployeesController(CompanyContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<EmployeeDto>>> GetAll()
    {
        var employees = await _context.Employees
            .AsNoTracking()
            .Include(e => e.Department)
            .Select(e => new EmployeeDto
            {
                Id = e.Id,
                Name = e.Name,
                Email = e.Email,
                Salary = e.Salary,
                DepartmentId = e.DepartmentId,
                DepartmentName = e.Department.Name
            })
            .ToListAsync();

        return Ok(employees);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<EmployeeDto>> GetById(int id)
    {
        var employee = await _context.Employees
            .AsNoTracking()
            .Include(e => e.Department)
            .Where(e => e.Id == id)
            .Select(e => new EmployeeDto
            {
                Id = e.Id,
                Name = e.Name,
                Email = e.Email,
                Salary = e.Salary,
                DepartmentId = e.DepartmentId,
                DepartmentName = e.Department.Name
            })
            .FirstOrDefaultAsync();

        if (employee is null)
        {
            return NotFound(new { message = $"Employee with ID {id} was not found." });
        }

        return Ok(employee);
    }

    [HttpGet("department/{departmentId:int}")]
    public async Task<ActionResult<IEnumerable<EmployeeDto>>> GetByDepartment(int departmentId)
    {
        var departmentExists = await _context.Departments.AnyAsync(d => d.Id == departmentId);
        if (!departmentExists)
        {
            return NotFound(new { message = $"Department with ID {departmentId} was not found." });
        }

        var employees = await _context.Employees
            .AsNoTracking()
            .Include(e => e.Department)
            .Where(e => e.DepartmentId == departmentId)
            .Select(e => new EmployeeDto
            {
                Id = e.Id,
                Name = e.Name,
                Email = e.Email,
                Salary = e.Salary,
                DepartmentId = e.DepartmentId,
                DepartmentName = e.Department.Name
            })
            .ToListAsync();

        return Ok(employees);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<EmployeeDto>> Create([FromBody] EmployeeRequestDto request)
    {
        var email = request.Email.Trim();

        var department = await _context.Departments.FindAsync(request.DepartmentId);
        if (department is null)
        {
            return BadRequest(new { message = $"Department with ID {request.DepartmentId} does not exist." });
        }

        var emailExists = await _context.Employees.AnyAsync(e => e.Email == email);
        if (emailExists)
        {
            return BadRequest(new { message = $"An employee with email '{email}' already exists." });
        }

        var employee = new Employee
        {
            Name = request.Name.Trim(),
            Email = email,
            Salary = request.Salary,
            DepartmentId = request.DepartmentId
        };

        _context.Employees.Add(employee);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = employee.Id }, ToDto(employee, department.Name));
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<EmployeeDto>> Update(int id, [FromBody] EmployeeRequestDto request)
    {
        var employee = await _context.Employees.FindAsync(id);
        if (employee is null)
        {
            return NotFound(new { message = $"Employee with ID {id} was not found." });
        }

        var email = request.Email.Trim();

        var department = await _context.Departments.FindAsync(request.DepartmentId);
        if (department is null)
        {
            return BadRequest(new { message = $"Department with ID {request.DepartmentId} does not exist." });
        }

        var emailExists = await _context.Employees.AnyAsync(e => e.Email == email && e.Id != id);
        if (emailExists)
        {
            return BadRequest(new { message = $"An employee with email '{email}' already exists." });
        }

        employee.Name = request.Name.Trim();
        employee.Email = email;
        employee.Salary = request.Salary;
        employee.DepartmentId = request.DepartmentId;

        await _context.SaveChangesAsync();

        return Ok(ToDto(employee, department.Name));
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        var employee = await _context.Employees.FindAsync(id);
        if (employee is null)
        {
            return NotFound(new { message = $"Employee with ID {id} was not found." });
        }

        _context.Employees.Remove(employee);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private static EmployeeDto ToDto(Employee employee, string departmentName) => new()
    {
        Id = employee.Id,
        Name = employee.Name,
        Email = employee.Email,
        Salary = employee.Salary,
        DepartmentId = employee.DepartmentId,
        DepartmentName = departmentName
    };
}
