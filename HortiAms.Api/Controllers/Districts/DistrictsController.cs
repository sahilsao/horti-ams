using HortiAms.Shared.Interfaces.Districts;
using Microsoft.AspNetCore.Mvc;

namespace HortiAms.Api.Controllers.Districts
{
    [Route("api/[controller]")]
    [ApiController]
    public class DistrictsController : ControllerBase
    {
        private readonly IDistrictsService _districtService;

        public DistrictsController(IDistrictsService districtService)
        {
            _districtService = districtService;
        }

        [HttpGet]
        public async Task<IActionResult> GetDistricts()
        {
            var result = await _districtService.GetDistrictsAsync();

            if (!result.IsSuccess)
                return Problem(detail: result.Error, statusCode: 500);

            return Ok(result.Value);
        }
    }
}
