using AutoMapper;
using EmployeeManagementUsingDto.Data;
using EmployeeManagementUsingDto.DTOs.Department;
using EmployeeManagementUsingDto.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagementUsingDto.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DepartmentController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;

        public DepartmentController(AppDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        // ✅ GET: api/department
        [HttpGet]
        public async Task<ActionResult<IEnumerable<DepartmentResponseDto>>> GetDepartments()
        {
            var departments = await _context.Departments
                .Include(d => d.Employees) // eager loading employees
                .ToListAsync();

            return Ok(_mapper.Map<List<DepartmentResponseDto>>(departments));
        }

        // ✅ GET: api/department/5
        [HttpGet("{id}")]
        public async Task<ActionResult<DepartmentResponseDto>> GetDepartment(int id)
        {
            var department = await _context.Departments
                .Include(d => d.Employees)
                .FirstOrDefaultAsync(d => d.Id == id);

            if (department == null)
                return NotFound();

            return Ok(_mapper.Map<DepartmentResponseDto>(department));
        }

        // ✅ POST: api/department
        [HttpPost]
        public async Task<ActionResult<DepartmentResponseDto>> CreateDepartment([FromBody] CreateDepartmentDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var department = _mapper.Map<Department>(dto);

            _context.Departments.Add(department);
            await _context.SaveChangesAsync();

            var response = _mapper.Map<DepartmentResponseDto>(department);

            return CreatedAtAction(nameof(GetDepartment), new { id = department.Id }, response);
        }

        // ✅ DELETE: api/department/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteDepartment(int id)
        {
            var department = await _context.Departments.FindAsync(id);
            if (department == null)
                return NotFound();

            _context.Departments.Remove(department);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
