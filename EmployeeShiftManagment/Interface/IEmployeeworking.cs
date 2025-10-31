using EmployeeShiftManagment.CommenResponse;
using EmployeeShiftManagment.DTO_s;

namespace EmployeeShiftManagment.Interface
{
    public interface IEmployeeworking
    {
        Task<CommenApi<IEnumerable<WorkingHoursDto>>> GetTotalWorkingHours(DateTime startDate, DateTime endDate);
        Task<CommenApi<WorkingHoursDto>> TopWorker();


    }
}
