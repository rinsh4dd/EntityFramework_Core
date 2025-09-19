namespace EmployeeManagementUsingDto.Models
{
    public class Employee
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }

        public int DepartmentId { get; set; }
        public virtual Department Department { get; set; }
    }
}
