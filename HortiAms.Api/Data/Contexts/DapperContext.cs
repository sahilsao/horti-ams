using MySqlConnector;
using System.Data;

namespace HortiAms.Api.Data.Contexts
{
    public class DapperContext
    {
        private readonly IConfiguration _configuration;

        public DapperContext(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public IDbConnection CreateConnection_HorticultureAMSConn()
            => new MySqlConnection(_configuration.GetConnectionString("HorticultureAMSConn"));
    }
}
