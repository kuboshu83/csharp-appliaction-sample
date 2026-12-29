using System.ComponentModel.DataAnnotations;
using Microsoft.Extensions.Configuration;

namespace Demo;

public sealed class ApplicationOptions
{
    [Required]
    [RegularExpression(@"^.*demo.*$")]
    [ConfigurationKeyName("host_name")]
    public string? Name { get; set; }
}

public sealed class DatabaseOptions
{
    [Required]
    [ConfigurationKeyName("host_name")]
    public string? Host { get; set; }

    [Required]
    [ConfigurationKeyName("db_name")]
    public string? DbName { get; set; }

    [Required]
    [Range(1, 10)]
    [ConfigurationKeyName("connection_timeout")]
    public int Timeout { get; set; }
}