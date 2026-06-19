using Microsoft.Data.SqlClient;

namespace TauriPdv.Api.Database;

public sealed class SqlConnectionFactory(string connectionString)
{
    public SqlConnection Create() => new(connectionString);
}
