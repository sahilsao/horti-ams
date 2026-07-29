using HortiAms.Api.Services.Blocks;
using Microsoft.AspNetCore.Mvc;

namespace HortiAms.Api.Controllers.Blocks
{
    [Route("api/[controller]")]
    [ApiController]
    public class BlocksController(IBlocksService blocksService) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> GetBlocks([FromQuery] string districtId)
        {
            var result = await blocksService.GetBlocksAsync(districtId);

            if (!result.IsSuccess)
                return Problem(detail: result.Error, statusCode: 500);

            return Ok(result.Value);
        }
    }
}
