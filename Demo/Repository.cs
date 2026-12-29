using Microsoft.Extensions.Logging;

namespace Demo;

public sealed class UserRepository(string connectionString, ILogger<UserRepository> logger)
{
    private readonly string _connectionString = connectionString;
    private readonly ILogger _logger = logger;

    public void Save()
    {
        _logger.LogInformation("user repository connection string is {ConnectionString}", _connectionString);
        _logger.LogInformation("user repository save method is called");
    }
}

public sealed class GroupRepository(string connectionString, ILogger<GroupRepository> logger)
{
    private readonly string _connectionString = connectionString;
    private readonly ILogger _logger = logger;

    public void Save()
    {
        _logger.LogInformation("group repository connection string is {ConnectionString}", _connectionString);
        _logger.LogInformation("group repository save method is called");
    }
}