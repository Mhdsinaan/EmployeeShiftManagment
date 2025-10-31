using EmployeeShiftManagment.CommenResponse;
using EmployeeShiftManagment.Context;
using EmployeeShiftManagment.DTO_s;
using EmployeeShiftManagment.Interface;
using EmployeeShiftManagment.Models;
using Microsoft.EntityFrameworkCore;

namespace EmployeeShiftManagment.Service
{
    public class ShiftManagementService : IShiftManagement
    {
        private readonly MyContext _context;

        public ShiftManagementService(MyContext context)
        {
            _context = context;
        }

        public async Task<CommenApi<string>> AssignShift(CreateShiftDto shiftDto)
        {
            var employee = await _context.Employees
                .FirstOrDefaultAsync(e => e.ID == shiftDto.EmployeeId && e.IsActive==true);

            if (employee == null)
                return new CommenApi<string>("404", "Employee not found ", null);

          
            bool overlap = await _context.Shifts
                .AnyAsync(s =>
                    s.EmployeeID == shiftDto.EmployeeId &&
                    !s.IsDelete &&
                    ((shiftDto.StartTime >= s.StartTime && shiftDto.StartTime < s.EndTime) ||
                     (shiftDto.EndTime > s.StartTime && shiftDto.EndTime <= s.EndTime) ||
                     (shiftDto.StartTime <= s.StartTime && shiftDto.EndTime >= s.EndTime))
                );

            if (overlap)
                return new CommenApi<string>("400", "Overlapping shift detected for this employee", null);

            var shift = new Shift
            {
                EmployeeID = shiftDto.EmployeeId,
                StartTime = shiftDto.StartTime,
                EndTime = shiftDto.EndTime,
                CreatedOn = DateTime.UtcNow
            };

            _context.Shifts.Add(shift);
            await _context.SaveChangesAsync();

            return new CommenApi<string>("200", "Shift assigned successfully", null);
        }

      
        public async Task<CommenApi<string>> UpdateShift(ShiftUpdateDto shiftDto)
        {
            Console.WriteLine($"Shift ID from DTO: {shiftDto.Id}");
            Console.WriteLine($"Total shifts in DB: {_context.Shifts.Count()}");

            var existingShift = await _context.Shifts.FirstOrDefaultAsync(s => s.Id == shiftDto.Id);
            if (existingShift == null)
                return new CommenApi<string>("404", "Shift not found", null);

            
            bool overlap = await _context.Shifts.AnyAsync(s =>
                s.EmployeeID== existingShift.EmployeeID &&
                s.Id != shiftDto.Id &&
                !s.IsDelete &&
                ((shiftDto.StartTime >= s.StartTime && shiftDto.StartTime < s.EndTime) ||
                 (shiftDto.EndTime > s.StartTime && shiftDto.EndTime <= s.EndTime) ||
                 (shiftDto.StartTime <= s.StartTime && shiftDto.EndTime >= s.EndTime))
            );

            if (overlap)
                return new CommenApi<string>("400", "Updated time overlaps with another shift", null);

            existingShift.StartTime = shiftDto.StartTime;
            existingShift.EndTime = shiftDto.EndTime;
            existingShift.ModifiedOn = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return new CommenApi<string>("200", "Shift updated successfully", null);
        }

        
        public async Task<CommenApi<string>> DeleteShift(int shiftId)
        {
            var shift = await _context.Shifts.FirstOrDefaultAsync(s => s.Id == shiftId && !s.IsDelete);
            if (shift == null)
                return new CommenApi<string>("404", "Shift not found", null);

            shift.IsDelete = true;
            shift.DeletedOn = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            return new CommenApi<string>("200", "Shift deleted successfully", null);
        }

        public async Task<CommenApi<IEnumerable<ShiftResponseDto>>> GetAllShift()
        {
            
            var shifts = await _context.Shifts
                .Where(s => !s.IsDelete)
                .Include(s => s.employee)
                .Select(s => new ShiftResponseDto
                {
                    Id = s.Id,
                    EmployeeId = s.EmployeeID,
                    EmployeeName = s.employee.EmployeeName,
                    StartTime = s.StartTime,
                    EndTime = s.EndTime
                })
                .ToListAsync();

            if (!shifts.Any())
                return new CommenApi<IEnumerable<ShiftResponseDto>>("404", "No shifts found", null);

            return new CommenApi<IEnumerable<ShiftResponseDto>>("200", "Shifts fetched successfully", shifts);
        }


        public async Task<CommenApi<ShiftResponseDto>> GetShiftById(int id)
        {
            var shift = await _context.Shifts
                .Include(s => s.employee)
                .FirstOrDefaultAsync(s => s.Id == id && !s.IsDelete);

            if (shift == null)
                return new CommenApi<ShiftResponseDto>("404", "Shift not found", null);

            var shiftResponse = new ShiftResponseDto
            {
                Id = shift.Id,
                EmployeeId = shift.EmployeeID,
                EmployeeName = shift.employee.EmployeeName,
                StartTime = shift.StartTime,
                EndTime = shift.EndTime
            };

            return new CommenApi<ShiftResponseDto>("200", "Shift details fetched successfully", shiftResponse);
        }
    }
}
