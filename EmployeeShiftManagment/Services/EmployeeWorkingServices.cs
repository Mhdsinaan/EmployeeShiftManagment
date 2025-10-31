using EmployeeShiftManagment.CommenResponse;
using EmployeeShiftManagment.Context;
using EmployeeShiftManagment.DTO_s;
using EmployeeShiftManagment.Interface;
using EmployeeShiftManagment.Models;
using Microsoft.EntityFrameworkCore;

namespace EmployeeShiftManagment.Services
{
    public class EmployeeWorkingServices : IEmployeeworking
    {
        private readonly MyContext _context;

        public EmployeeWorkingServices(MyContext context)
        {
            _context = context;
        }

        public async Task<CommenApi<IEnumerable<WorkingHoursDto>>> GetTotalWorkingHours(DateTime startDate, DateTime endDate)
        {
           
            var shifts = await _context.Shifts
                .Include(s => s.employee)
                .Where(s => !s.IsDelete && s.StartTime >= startDate && s.EndTime <= endDate)
                .ToListAsync();

           
            if (!shifts.Any())
                return new CommenApi<IEnumerable<WorkingHoursDto>>("404", "No shifts found in given date range", null);

        
            var result = shifts
                .GroupBy(s => new { s.EmployeeID, s.employee.EmployeeName })
                .Select(g => new WorkingHoursDto
                {
                    EmployeeId = g.Key.EmployeeID,
                    EmployeeName = g.Key.EmployeeName,
                    TotalHours = Math.Round(g.Sum(s => (s.EndTime - s.StartTime).TotalHours), 2)
                })
                .OrderByDescending(x => x.TotalHours)
                .ToList();

            return new CommenApi<IEnumerable<WorkingHoursDto>>("200", "Total working hours calculated successfully", result);
        }

        public async Task<CommenApi<WorkingHoursDto>> TopWorker()
        {
           var TopEmployee= await _context.Shifts.Where(s=>!s.IsDelete).GroupBy(e=>e.EmployeeID)
                .Select(s=> new
                {
                    employeeid=s.Key,
                    TotalWorkingHours=s.Sum(s=>EF.Functions.DateDiffHour(s.StartTime,s.EndTime))
                })
                .OrderByDescending(x => x.TotalWorkingHours)
        .FirstOrDefaultAsync();
            if (TopEmployee == null)
                return new CommenApi<WorkingHoursDto>("404", "No shift data found", null);

            var employee = await _context.Employees
                .FirstOrDefaultAsync(e => e.ID == TopEmployee.employeeid);

            if (employee == null)
                return new CommenApi<WorkingHoursDto>("404", "Employee not found", null);

            var result = new WorkingHoursDto
            {
                EmployeeId = employee.ID,
                EmployeeName = employee.EmployeeName,
                TotalHours = TopEmployee.TotalWorkingHours
            };

            return new CommenApi<WorkingHoursDto>("200", "Top worker fetched successfully", result);
        }
    }
}
