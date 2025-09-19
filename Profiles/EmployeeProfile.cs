using AutoMapper;
using EmployeeManagementUsingDto.DTOs.Employee;
using EmployeeManagementUsingDto.Models;


namespace EmployeeManagementUsingDto.Profiles
{
    public class EmployeeProfile:Profile
    {
        public EmployeeProfile()
        {
            CreateMap<CreateEmployeeDTO, Employee>();
            CreateMap<Employee, EmployeeResponseDTO>()
                .ForMember(dest => dest.DepartmentName,
                opt => opt.MapFrom(src => src.Department.DepartmentName));
        }
    }
}
