using EmployeeManagementUsingDto.Models;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagementUsingDto.Data
{
    public class AppDbContext : DbContext
    {
 

        public AppDbContext(DbContextOptions options) : base(options)
        {
        }

       public  DbSet<Employee> Employees { get; set; }
       public DbSet<Department> Departments { get; set; }
      
    }
}
