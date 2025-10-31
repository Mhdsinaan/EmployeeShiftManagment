using EmployeeShiftManagment.CommenResponse;
using EmployeeShiftManagment.DTO_s;
using EmployeeShiftManagment.Interface;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeShiftManagment.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmployeeController : ControllerBase
    {
        private readonly Iemployeemanagement _employeeService;

        public EmployeeController(Iemployeemanagement employeeService)
        {
            _employeeService = employeeService;
        }

        [HttpGet("active")]
        public async Task<IActionResult> GetActiveEmployees([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
        {
            var result = await _employeeService.GetActiveEmployeesAsync(pageNumber, pageSize);
            return Ok( result);
        }

        
        [HttpGet("{id}")]
        public async Task<IActionResult> GetEmployeeById(int id)
        {
            var result = await _employeeService.GetEmployeeDetails(id);
            return Ok( result);
        }

       
        [HttpPost]
        public async Task<IActionResult> AddEmployee([FromBody] EmployeeDto employee)
        {
            

            var result = await _employeeService.AddEmployee(employee);
            return Ok(result);
        }

      
        [HttpPut]
        public async Task<IActionResult> UpdateEmployee([FromBody] EmployeeUpdateDto employee)
        {
            if (!ModelState.IsValid)
                return BadRequest(new CommenApi<string>("400", "Invalid data", null));

            var result = await _employeeService.UpdateEmployee(employee);
            return Ok( result);
        }

       
        [HttpPut("deactivate/{id}")]
        public async Task<IActionResult> DeactivateEmployee(int id)
        {
            var result = await _employeeService.EmployeeStatus(id);
            return Ok(result);
        }
    }
}
