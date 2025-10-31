using EmployeeShiftManagment.Models;
using Microsoft.EntityFrameworkCore;

namespace EmployeeShiftManagment.Context
{
    public class MyContext : DbContext
    {
        public MyContext(DbContextOptions<MyContext> options) : base(options) { }

        public DbSet<Employee> Employees { get; set; }
        public DbSet<Shift> Shifts { get; set; }



    }
}
