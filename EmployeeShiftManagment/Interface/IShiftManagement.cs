using EmployeeShiftManagment.CommenResponse;
using EmployeeShiftManagment.DTO_s;

namespace EmployeeShiftManagment.Interface
{
    public interface IShiftManagement
    {
        Task<CommenApi<string>> AssignShift(CreateShiftDto shiftDto);
        Task<CommenApi<string>> UpdateShift(ShiftUpdateDto shiftDto);
        Task<CommenApi<string>> DeleteShift(int shiftId);
        Task<CommenApi<IEnumerable<ShiftResponseDto>>> GetAllShift();
        Task<CommenApi<ShiftResponseDto>> GetShiftById(int id);
    }
}
