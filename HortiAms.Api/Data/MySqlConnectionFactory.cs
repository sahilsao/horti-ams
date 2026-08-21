using MySqlConnector;
using System.Data;

namespace HortiAms.Api.Data;

public enum HortiDb
{
    Ams,        // maps to "HorticultureAmsConn"
}

public interface IDbConnectionFactory
{
    IDbConnection CreateConnection(HortiDb db = HortiDb.Ams);
}

public class MySqlConnectionFactory(IConfiguration configuration) : IDbConnectionFactory
{
    private static readonly Dictionary<HortiDb, string> ConnectionNames = new()
    {
        [HortiDb.Ams] = "HorticultureAmsConn"
    };

    public IDbConnection CreateConnection(HortiDb db = HortiDb.Ams)
    {
        var name = ConnectionNames[db];
        var connStr = configuration.GetConnectionString(name)
            ?? throw new InvalidOperationException($"Missing ConnectionStrings:{name} in appsettings.json");
        return new MySqlConnection(connStr);
    }
}
