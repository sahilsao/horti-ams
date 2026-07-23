using HortiAms.Shared.Dtos.Posts;
using HortiAms.Shared.Interfaces.Posts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HortiAms.Api.Controllers.Posts
{
    [Route("api/[controller]")]
    [ApiController]
    public class PostsController : ControllerBase
    {
        private readonly IPostsService _postService;

        public PostsController(IPostsService postService)
        {
            _postService = postService;
        }

        [HttpGet]
        [Authorize]
        public async Task<IActionResult> GetPosts()
        {
            var result = await _postService.GetPostsAsync();
            if (!result.IsSuccess) return Problem(detail: result.Error, statusCode: 500);
            return Ok(result.Value);
        }

        [HttpGet("{postCode}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetByCode(string postCode)
        {
            var result = await _postService.GetByCodeAsync(postCode);
            return result.IsSuccess ? Ok(result.Value) : NotFound(result.Error);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Add(PostsDto post)
        {
            var result = await _postService.AddAsync(post);
            return result.IsSuccess ? Ok(result.Value) : Problem(detail: result.Error, statusCode: 500);
        }

        [HttpPut]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Update(PostsDto post)
        {
            var result = await _postService.UpdateAsync(post);
            return result.IsSuccess ? Ok(result.Value) : Problem(detail: result.Error, statusCode: 500);
        }

        [HttpDelete("{postCode}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(string postCode)
        {
            var result = await _postService.DeleteAsync(postCode);
            return result.IsSuccess ? Ok(result.Value) : Problem(detail: result.Error, statusCode: 500);
        }
    }
}