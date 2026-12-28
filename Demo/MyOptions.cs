using Microsoft.Extensions.Configuration;

namespace Demo;

public sealed class ApplicationOptions
{
    public string? Name { get; set; }
}

public sealed class DatabaseOptions
{
    public string? Host { get; set; }

    [ConfigurationKeyName("db_name")] public string? DbName { get; set; }

    [ConfigurationKeyName("connection_timeout")]
    public int Timeout { get; set; }
}