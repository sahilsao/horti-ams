using HortiAms.Api.Common;
using HortiAms.Shared.Interfaces.Employee;
using HortiAms.Shared.Models.Employee;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HortiAms.Api.Controllers.Employee
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class EmployeeController : ControllerBase
    {
        private readonly IEmployeeService _employeeService;
        public EmployeeController(IEmployeeService employeeService) => _employeeService = employeeService;

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetAll()
        {
            var result = await _employeeService.GetAllAsync();
            return result.IsSuccess ? Ok(result.Value) : Problem(detail: result.Error, statusCode: 500);
        }

        [HttpGet("{employeeId:long}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetById(long employeeId)
        {
            var result = await _employeeService.GetByIdAsync(employeeId);
            return result.IsSuccess ? Ok(result.Value) : NotFound(result.Error);
        }

        [HttpGet("district")]
        [Authorize(Roles = "Admin,District")]
        public async Task<IActionResult> GetByDistrict([FromQuery] string? districtId)
        {
            var resolved = DistrictScopeHelper.Resolve(User, districtId, out var error);
            if (error is not null) return MapError(error.Value);

            var result = await _employeeService.GetByDistrictIdAsync(resolved!);
            return result.IsSuccess ? Ok(result.Value) : Problem(detail: result.Error, statusCode: 500);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Save(EmployeeModel model)
        {
            var result = await _employeeService.SaveAsync(model);
            return result.IsSuccess ? Ok(result.Value) : Problem(detail: result.Error, statusCode: 500);
        }

        [HttpDelete("{employeeId:long}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(long employeeId)
        {
            var result = await _employeeService.DeleteAsync(employeeId);
            return result.IsSuccess ? Ok(result.Value) : Problem(detail: result.Error, statusCode: 500);
        }

        private IActionResult MapError(IActionResultLike error) => error switch
        {
            IActionResultLike.Unauthorized => Unauthorized(),
            IActionResultLike.BadRequest => BadRequest("districtId is required for Admin requests."),
            _ => Forbid()
        };
    }
}
