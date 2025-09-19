using EmployeeManagementUsingDto.DTOs.Employee;

public class DepartmentResponseDto
{
    public int Id { get; set; }
    public string DepartmentName { get; set; }
    public List<EmployeeResponseDTO>? Employees { get; set; } // optional if you want to include
}
