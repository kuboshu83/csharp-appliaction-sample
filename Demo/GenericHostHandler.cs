using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using NLog.Extensions.Logging;

namespace Demo;

public sealed class GenericHostHandler
{
    private readonly HostApplicationBuilder _builder = new();

    public void Run(CommandLineOptions options)
    {
        SetupLogging();
        SetupOptions(options);
        SetupServices();
        var host = _builder.Build();
        var app = host.Services.GetRequiredService<MyClass>();
        app.Execute();
    }

    private void SetupLogging()
    {
        _builder.Logging.ClearProviders();
        _builder.Logging.AddNLog();
    }

    private void SetupOptions(CommandLineOptions options)
    {
        var commandLineOptions = new Dictionary<string, string?>();
        if (options.UsersDbHostName != null) commandLineOptions["databases:users:host_name"] = options.UsersDbHostName;
        if (options.GroupsDbHostName != null)
            commandLineOptions["databases:groups:host_name"] = options.GroupsDbHostName;
        _builder.Configuration.AddInMemoryCollection(commandLineOptions);

        _builder.Services.AddOptions<ApplicationOptions>()
            .Bind(_builder.Configuration.GetSection("application"))
            .ValidateDataAnnotations();

        _builder.Services.AddOptions<DatabaseOptions>("users")
            .Bind(_builder.Configuration.GetSection("databases:users"))
            .ValidateDataAnnotations();

        _builder.Services.AddOptions<DatabaseOptions>("groups")
            .Bind(_builder.Configuration.GetSection("databases:groups"))
            .ValidateDataAnnotations();
    }

    private void SetupServices()
    {
        _builder.Services.AddSingleton<MyClass>();
        _builder.Services.AddSingleton<UserRepository>(sp =>
        {
            var options = sp.GetRequiredService<IOptionsMonitor<DatabaseOptions>>().Get("users");
            var connectionString = new ConnectionStringBuilder(options).Build();
            var logger = sp.GetRequiredService<ILogger<UserRepository>>();
            return new UserRepository(connectionString, logger);
        });
        _builder.Services.AddSingleton<GroupRepository>(sp =>
        {
            var option = sp.GetRequiredService<IOptionsMonitor<DatabaseOptions>>().Get("groups");
            var connectionString = new ConnectionStringBuilder(option).Build();
            var logger = sp.GetRequiredService<ILogger<GroupRepository>>();
            return new GroupRepository(connectionString, logger);
        });
    }
}