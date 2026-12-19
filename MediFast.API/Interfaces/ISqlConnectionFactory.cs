using Microsoft.Data.SqlClient;

namespace MediFast.API.Interfaces;

public interface ISqlConnectionFactory
{
    SqlConnection CreateConnection();
}
