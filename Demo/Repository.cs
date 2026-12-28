using Microsoft.Extensions.Logging;

namespace Demo;

public sealed class UserRepository
{
    private readonly string _connectionString;
    private readonly ILogger _logger;

    public UserRepository(string connectionString, ILogger<UserRepository> logger)
    {
        _connectionString = connectionString;
        _logger = logger;
    }

    public void Save()
    {
        _logger.LogInformation("user repository connection string is {ConnectionString}", _connectionString);
        _logger.LogInformation("user repository save method is called");
    }
}

public sealed class GroupRepository
{
    private readonly string _connectionString;
    private readonly ILogger _logger;

    public GroupRepository(string connectionString, ILogger<GroupRepository> logger)
    {
        _connectionString = connectionString;
        _logger = logger;
    }

    public void Save()
    {
        _logger.LogInformation("group repository connection string is {ConnectionString}", _connectionString);
        _logger.LogInformation("group repository save method is called");
    }
}