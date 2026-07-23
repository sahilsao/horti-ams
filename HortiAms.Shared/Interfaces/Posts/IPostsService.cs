using HortiAms.Shared.Common;
using HortiAms.Shared.Dtos.Posts;

namespace HortiAms.Shared.Interfaces.Posts
{
    public interface IPostsService
    {
        Task<Result<List<PostsDto>>> GetPostsAsync();
        Task<Result<PostsDto>> GetByCodeAsync(string postCode);
        Task<Result<string>> AddAsync(PostsDto post);
        Task<Result<bool>> UpdateAsync(PostsDto post);
        Task<Result<bool>> DeleteAsync(string postCode);
    }
}
