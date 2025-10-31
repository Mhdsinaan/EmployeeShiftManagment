using EmployeeShiftManagment.CommenResponse;
using EmployeeShiftManagment.DTO_s;
using EmployeeShiftManagment.Interface;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeShiftManagment.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ShiftController : ControllerBase
    {
        private readonly IShiftManagement _shiftService;

        public ShiftController(IShiftManagement shiftService)
        {
            _shiftService = shiftService;
        }

        [HttpPost("assign")]
        public async Task<IActionResult> AssignShift([FromBody] CreateShiftDto shiftDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(new CommenApi<string>("400", "Invalid input", null));

            var response = await _shiftService.AssignShift(shiftDto);
            return Ok( response);
        }

       
        [HttpPatch("update")]
        public async Task<IActionResult> UpdateShift([FromBody] ShiftUpdateDto shiftDto)
        { 

            var response = await _shiftService.UpdateShift(shiftDto);
            return Ok( response);
        }

      
        [HttpDelete("deleteById")]
        public async Task<IActionResult> DeleteShift(int id)
        {
            var response = await _shiftService.DeleteShift(id);
            return Ok(response);
        }

      
        [HttpGet("get-all")]
        public async Task<IActionResult> GetAllShifts()
        {
            var response = await _shiftService.GetAllShift();
            return Ok( response);
        }

     
        [HttpGet("getById")]
        public async Task<IActionResult> GetShiftById(int id)
        {
            var response = await _shiftService.GetShiftById(id);
            return Ok( response);
        }
    }
}
