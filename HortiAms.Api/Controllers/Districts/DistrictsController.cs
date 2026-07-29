using HortiAms.Api.Services.Districts;
using Microsoft.AspNetCore.Mvc;

namespace HortiAms.Api.Controllers.Districts
{
    [Route("api/[controller]")]
    [ApiController]
    public class DistrictsController(IDistrictsService districtService) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> GetDistricts()
        {
            var result = await districtService.GetDistrictsAsync();

            if (!result.IsSuccess)
                return Problem(detail: result.Error, statusCode: 500);

            return Ok(result.Value);
        }
    }
}
