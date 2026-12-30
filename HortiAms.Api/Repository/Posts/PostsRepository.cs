using Dapper;
using HortiAms.Api.Data;
using HortiAms.Shared.Common;
using HortiAms.Shared.Dtos.Posts;

namespace HortiAms.Api.Repository.Posts
{
    public class PostsRepository(MySqlConnectionFactory dbFactory)
    {
        public async Task<Result<List<PostsDto>>> GetPostsAsync()
        {

            using var connection = dbFactory.CreateConnection(HortiDb.Ams);

            const string sql = """            
                SELECT postcode as PostCode, postname_en AS PostNameEng, postname_hi AS PostNameHin
                FROM mas_employeeposts ORDER BY PostCode
                """;

            var result = await connection.QueryAsync<PostsDto>(sql);
            return Result<List<PostsDto>>.Success(result.ToList());

        }

        public async Task<Result<PostsDto>> GetByCodeAsync(string postCode)
        {

            using var connection = dbFactory.CreateConnection(HortiDb.Ams);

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

        public async Task<Result<string>> AddAsync(PostsDto post)
        {

            using var connection = dbFactory.CreateConnection(HortiDb.Ams);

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

        public async Task<Result<bool>> UpdateAsync(PostsDto post)
        {
            using var connection = dbFactory.CreateConnection(HortiDb.Ams);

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

        public async Task<Result<bool>> DeleteAsync(string postCode)
        {
            using var connection = dbFactory.CreateConnection(HortiDb.Ams);

            const string sql = "DELETE FROM mas_employeeposts WHERE postcode = @postcode";
            var rows = await connection.ExecuteAsync(sql, new { postcode = postCode });

            return rows > 0
                ? Result<bool>.Success(true)
                : Result<bool>.Failure("Post not found.");

        }
    }
}
