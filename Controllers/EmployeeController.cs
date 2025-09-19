using AutoMapper;
using EmployeeManagementUsingDto.Data;
using EmployeeManagementUsingDto.DTOs.Employee;
using EmployeeManagementUsingDto.Models;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class EmployeeController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly IMapper _mapper;

    public EmployeeController(AppDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    [HttpPost]
    public async Task<IActionResult> CreateEmployee(CreateEmployeeDTO dto)
    {
        var employee = _mapper.Map<Employee>(dto);

        _context.Employees.Add(employee);
        await _context.SaveChangesAsync();

        var response = _mapper.Map<EmployeeResponseDTO>(employee);
        return Ok(response);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetEmployee(int id)
    {
        var employee = await _context.Employees.FindAsync(id);
        if (employee == null) return NotFound();

        var response = _mapper.Map<EmployeeResponseDTO>(employee);
        return Ok(response);
    }
}
