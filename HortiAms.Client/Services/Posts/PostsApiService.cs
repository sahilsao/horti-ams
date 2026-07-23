using System.Net.Http.Json;
using HortiAms.Shared.Common;
using HortiAms.Shared.Dtos.Posts;
using HortiAms.Shared.Interfaces.Posts;

namespace HortiAms.Client.Services.Posts
{
    public class PostsApiService : IPostsService
    {
        private readonly HttpClient _http;

        public PostsApiService(HttpClient http)
        {
            _http = http;
        }

        public async Task<Result<List<PostsDto>>> GetPostsAsync()
        {
            try
            {
                var data = await _http.GetFromJsonAsync<List<PostsDto>>("api/posts");
                return Result<List<PostsDto>>.Success(data ?? new List<PostsDto>());
            }
            catch (Exception ex)
            {
                return Result<List<PostsDto>>.Failure($"Failed to fetch posts: {ex.Message}");
            }
        }

        public async Task<Result<PostsDto>> GetByCodeAsync(string postCode)
        {
            try
            {
                var response = await _http.GetAsync($"api/posts/{Uri.EscapeDataString(postCode)}");
                if (!response.IsSuccessStatusCode)
                    return Result<PostsDto>.Failure("Post not found.");
                var data = await response.Content.ReadFromJsonAsync<PostsDto>();
                return data is not null ? Result<PostsDto>.Success(data) : Result<PostsDto>.Failure("Post not found.");
            }
            catch (Exception ex)
            {
                return Result<PostsDto>.Failure($"Post lookup failed: {ex.Message}");
            }
        }

        public async Task<Result<string>> AddAsync(PostsDto post)
        {
            try
            {
                var response = await _http.PostAsJsonAsync("api/posts", post);
                if (!response.IsSuccessStatusCode)
                    return Result<string>.Failure(await response.Content.ReadAsStringAsync());
                var code = await response.Content.ReadFromJsonAsync<string>();
                return Result<string>.Success(code ?? post.PostCode);
            }
            catch (Exception ex)
            {
                return Result<string>.Failure($"Failed to add post: {ex.Message}");
            }
        }

        public async Task<Result<bool>> UpdateAsync(PostsDto post)
        {
            try
            {
                var response = await _http.PutAsJsonAsync("api/posts", post);
                if (!response.IsSuccessStatusCode)
                    return Result<bool>.Failure(await response.Content.ReadAsStringAsync());
                return Result<bool>.Success(true);
            }
            catch (Exception ex)
            {
                return Result<bool>.Failure($"Failed to update post: {ex.Message}");
            }
        }

        public async Task<Result<bool>> DeleteAsync(string postCode)
        {
            try
            {
                var response = await _http.DeleteAsync($"api/posts/{Uri.EscapeDataString(postCode)}");
                if (!response.IsSuccessStatusCode)
                    return Result<bool>.Failure(await response.Content.ReadAsStringAsync());
                return Result<bool>.Success(true);
            }
            catch (Exception ex)
            {
                return Result<bool>.Failure($"Failed to delete post: {ex.Message}");
            }
        }
    }
}