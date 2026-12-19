using MediFast.API.Interfaces;
using Microsoft.Data.SqlClient;

namespace MediFast.API.Data;

public class SqlConnectionFactory(IConfiguration configuration) : ISqlConnectionFactory
{
    public SqlConnection CreateConnection()
    {
        var cs = configuration.GetConnectionString("DefaultConnection");
        if (string.IsNullOrWhiteSpace(cs))
            throw new InvalidOperationException("No se encontró ConnectionStrings:DefaultConnection.");

        return new SqlConnection(cs);
    }
}
