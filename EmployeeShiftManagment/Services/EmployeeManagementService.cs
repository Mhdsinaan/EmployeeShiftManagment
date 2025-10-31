using EmployeeShiftManagment.CommenResponse;
using EmployeeShiftManagment.Context;
using EmployeeShiftManagment.DTO_s;
using EmployeeShiftManagment.Interface;
using EmployeeShiftManagment.Models;
using Microsoft.EntityFrameworkCore;

namespace EmployeeShiftManagment.Service
{
    public class EmployeeManagementService : Iemployeemanagement
    {
        private readonly MyContext _context;

        public EmployeeManagementService(MyContext context)
        {
            _context = context;
        }

        public async Task<CommenApi<IEnumerable<EmployeeDto>>> GetActiveEmployeesAsync(int pageNumber, int pageSize)
        {
            var employees = await _context.Employees
                .Where(e => e.IsActive)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(e => new EmployeeDto
                {
                  
                    EmployeeName = e.EmployeeName,
                    Email = e.Email,
                  
                })
                .ToListAsync();

            if (employees.Any())
                return new CommenApi<IEnumerable<EmployeeDto>>("200", "Active employees fetched successfully", employees);
            else
                return new CommenApi<IEnumerable<EmployeeDto>>("404", "No active employees found", null);
        }



        public async Task<CommenApi<EmployeeDto>> GetEmployeeDetails(int id)
        {
            var employee = await _context.Employees.FirstOrDefaultAsync(e => e.ID == id && !e.IsDelete);
            if (employee == null)
                return new CommenApi<EmployeeDto>("404", "Employee not found", null);

            var employeeDto = new EmployeeDto
            {
                EmployeeName = employee.EmployeeName,
                Email = employee.Email,
              
            };

            return new CommenApi<EmployeeDto>("200", "Employee details fetched successfully", employeeDto);
        }


        public async Task<CommenApi<string>> AddEmployee(EmployeeDto employee)
        {
            var employees = await _context.Employees.FirstOrDefaultAsync(p => p.Email == employee.Email && !p.IsDelete);
            if (employees != null)
                return new CommenApi<string>("400", "Employee with this email already exists", null);


            var newEmployee = new Employee
            {
                EmployeeName = employee.EmployeeName,
                Email = employee.Email,
                CreatedOn = DateTime.Now,
                IsActive = true
            };

            _context.Employees.Add(newEmployee);
            await _context.SaveChangesAsync();

            return new CommenApi<string>("200", "Employee added successfully", null);
        }

        public async Task<CommenApi<string>> UpdateEmployee(EmployeeUpdateDto employee)
        {
            var existing = await _context.Employees.FirstOrDefaultAsync(e => e.ID == employee.Id);
            if (existing == null)
                return new CommenApi<string>("404", "Employee not found", null);

            existing.EmployeeName = employee.EmployeeName;
            existing.Email = employee.Email;
            existing.ModifiedOn = DateTime.Now;

            await _context.SaveChangesAsync();
            return new CommenApi<string>("200", "Employee updated successfully", null);
        }


        public async Task<CommenApi<string>> EmployeeStatus(int id)
        {
            var employee = await _context.Employees.FirstOrDefaultAsync(e => e.ID == id);
            if (employee == null)
                return new CommenApi<string>("404", "Employee not found", null);

            employee.IsActive = !employee.IsActive; 
            employee.ModifiedOn = DateTime.Now;

            await _context.SaveChangesAsync();

            string status = employee.IsActive ? "activated" : "deactivated";
            return new CommenApi<string>("200", $"Employee {status} successfully", null);
        }

    }
}
