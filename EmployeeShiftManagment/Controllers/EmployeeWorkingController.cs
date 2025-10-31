using EmployeeShiftManagment.CommenResponse;
using EmployeeShiftManagment.Interface;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeShiftManagment.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeWorkingController : ControllerBase
    {
        private readonly IEmployeeworking _employeeWorkingService;

        public EmployeeWorkingController(IEmployeeworking employeeWorkingService)
        {
            _employeeWorkingService = employeeWorkingService;
        }

       
        [HttpGet("total-working-hours")]
        public async Task<IActionResult> GetTotalWorkingHours([FromQuery] DateTime startDate, [FromQuery] DateTime endDate)
        {
            if (startDate == default || endDate == default)
                return BadRequest();

            var result = await _employeeWorkingService.GetTotalWorkingHours(startDate, endDate);
            return Ok(result);
        }
        [HttpGet("top-worker")]
        public async Task<IActionResult> GetTopWorker()
        {
            var result = await _employeeWorkingService.TopWorker();
            return Ok( result);
        }
    }
}
