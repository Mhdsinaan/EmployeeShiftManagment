using EmployeeShiftManagment.CommenResponse;
using EmployeeShiftManagment.DTO_s;
using EmployeeShiftManagment.Models;

namespace EmployeeShiftManagment.Interface
{
    public interface Iemployeemanagement
    {
        Task<CommenApi<IEnumerable<EmployeeDto>>> GetActiveEmployeesAsync(int pageNumber, int pageSize);
        Task<CommenApi<EmployeeDto?>> GetEmployeeDetails(int id);
        Task<CommenApi<string>> AddEmployee(EmployeeDto employee);
        Task<CommenApi<string>> UpdateEmployee(EmployeeUpdateDto employee);
        Task<CommenApi<string>> EmployeeStatus(int id);

    }
}
