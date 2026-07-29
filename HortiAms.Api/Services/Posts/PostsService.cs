using Dapper;
using HortiAms.Api.Data.Contexts;
using HortiAms.Shared.Common;
using HortiAms.Shared.Dtos.Posts;
using HortiAms.Api.Services.Posts;

namespace HortiAms.Api.Services.Posts
{
    public interface IPostsService
    {
        Task<Result<List<PostsDto>>> GetPostsAsync();
        Task<Result<PostsDto>> GetByCodeAsync(string postCode);
        Task<Result<string>> AddAsync(PostsDto post);
        Task<Result<bool>> UpdateAsync(PostsDto post);
        Task<Result<bool>> DeleteAsync(string postCode);
    }
    public class PostsService(DapperContext db) : IPostsService
    {
        public async Task<Result<List<PostsDto>>> GetPostsAsync()
        {
            try
            {
                using var connection = db.CreateConnection_HorticultureAMSConn();

                const string sql = """            
                SELECT postcode as PostCode, postname_en AS PostNameEng, postname_hi AS PostNameHin
                FROM mas_employeeposts ORDER BY PostCode
                """;

                var result = await connection.QueryAsync<PostsDto>(sql);
                return Result<List<PostsDto>>.Success(result.ToList());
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
                using var connection = db.CreateConnection_HorticultureAMSConn();

                const string sql = """
                SELECT postcode AS PostCode, postname_en AS PostNameEng, postname_hi AS PostNameHin
                FROM mas_employeeposts
                WHERE postcode = @postcode
                """;

                var result = await connection.QueryFirstOrDefaultAsync<PostsDto>(sql, new { postcode = postCode });

                return result is not null
                    ? Result<PostsDto>.Success(result)
                    : Result<PostsDto>.Failure("Post not found.");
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
                using var connection = db.CreateConnection_HorticultureAMSConn();

                const string sql = """
                INSERT INTO mas_employeeposts (postcode, postname_en, postname_hi)
                VALUES (@PostCode, @PostNameEng, @PostNameHin)
                """;

                var rows = await connection.ExecuteAsync(sql, new
                {
                    post.PostCode,
                    post.PostNameEng,
                    post.PostNameHin
                });

                return rows > 0
                    ? Result<string>.Success(post.PostCode)
                    : Result<string>.Failure("Insert affected 0 rows.");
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
                using var connection = db.CreateConnection_HorticultureAMSConn();

                const string sql = """
                UPDATE mas_employeeposts
                SET postname_en = @PostNameEng,
                    postname_hi = @PostNameHin
                WHERE postcode = @PostCode
                """;

                var rows = await connection.ExecuteAsync(sql, new
                {
                    post.PostNameEng,
                    post.PostNameHin,
                    post.PostCode
                });

                return rows > 0
                    ? Result<bool>.Success(true)
                    : Result<bool>.Failure("Post not found or not updated.");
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
                using var connection = db.CreateConnection_HorticultureAMSConn();

                const string sql = "DELETE FROM mas_employeeposts WHERE postcode = @postcode";
                var rows = await connection.ExecuteAsync(sql, new { postcode = postCode });

                return rows > 0
                    ? Result<bool>.Success(true)
                    : Result<bool>.Failure("Post not found.");
            }
            catch (Exception ex)
            {
                return Result<bool>.Failure($"Failed to delete post: {ex.Message}");
            }
        }
    }
}
