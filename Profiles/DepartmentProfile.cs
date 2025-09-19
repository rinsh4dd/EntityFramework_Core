using AutoMapper;
using EmployeeManagementUsingDto.DTOs.Department;
using EmployeeManagementUsingDto.Models;

public class DepartmentProfile : Profile
{
    public DepartmentProfile()
    {
        // Tell AutoMapper how to map CreateDepartmentDto → Department
        CreateMap<CreateDepartmentDto, Department>();

        // (Optional) If you need reverse mapping
        CreateMap<Department, CreateDepartmentDto>();
    }
}
