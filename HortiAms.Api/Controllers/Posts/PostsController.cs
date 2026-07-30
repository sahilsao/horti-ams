using HortiAms.Shared.Dtos.Posts;
using HortiAms.Api.Repository.Posts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HortiAms.Api.Controllers.Posts
{
    [Route("api/[controller]")]
    [ApiController]
    public class PostsController(IPostsRepository postRepository) : ControllerBase
    {
        [HttpGet]
        [Authorize]
        public async Task<IActionResult> GetPosts()
        {
            var result = await postRepository.GetPostsAsync();
            if (!result.IsSuccess) return Problem(detail: result.Error, statusCode: 500);
            return Ok(result.Value);
        }

        [HttpGet("{postCode}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetByCode(string postCode)
        {
            var result = await postRepository.GetByCodeAsync(postCode);
            return result.IsSuccess ? Ok(result.Value) : NotFound(result.Error);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Add(PostsDto post)
        {
            var result = await postRepository.AddAsync(post);
            return result.IsSuccess ? Ok(result.Value) : Problem(detail: result.Error, statusCode: 500);
        }

        [HttpPut]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Update(PostsDto post)
        {
            var result = await postRepository.UpdateAsync(post);
            return result.IsSuccess ? Ok(result.Value) : Problem(detail: result.Error, statusCode: 500);
        }

        [HttpDelete("{postCode}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(string postCode)
        {
            var result = await postRepository.DeleteAsync(postCode);
            return result.IsSuccess ? Ok(result.Value) : Problem(detail: result.Error, statusCode: 500);
        }
    }
}