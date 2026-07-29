using MySqlConnector;
using System.Data;

namespace HortiAms.Api.Data.Contexts
{
    public class DapperContext(IConfiguration configuration)
    {
        public IDbConnection CreateConnection_HorticultureAMSConn()
            => new MySqlConnection(configuration.GetConnectionString("HorticultureAMSConn"));
    }
}
