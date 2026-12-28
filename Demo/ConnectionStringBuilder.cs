using Microsoft.Data.SqlClient;

namespace Demo;

public sealed class ConnectionStringBuilder(DatabaseOptions options)
{
    private readonly DatabaseOptions _options = options;

    public string Build()
    {
        var builder = new SqlConnectionStringBuilder
        {
            DataSource = _options.Host,
            InitialCatalog = _options.DbName,
            ConnectTimeout = _options.Timeout
        };
        return builder.ConnectionString;
    }
}