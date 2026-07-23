using HortiAms.Shared.Interfaces.Blocks;
using Microsoft.AspNetCore.Mvc;

namespace HortiAms.Api.Controllers.Blocks
{
    [Route("api/[controller]")]
    [ApiController]
    public class BlocksController : ControllerBase
    {
        private readonly IBlocksService _blocksService;

        public BlocksController(IBlocksService blocksService)
        {
            _blocksService = blocksService;
        }

        [HttpGet]
        public async Task<IActionResult> GetBlocks([FromQuery] string districtId)
        {
            var result = await _blocksService.GetBlocksAsync(districtId);

            if (!result.IsSuccess)
                return Problem(detail: result.Error, statusCode: 500);

            return Ok(result.Value);
        }
    }
}
