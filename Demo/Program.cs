using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using NLog.Extensions.Logging;

namespace Demo;

internal class Program
{
    private static void Main(string[] args)
    {
        var commandLineHandler = new CommandLineHandler(args);
        commandLineHandler.Execute(options => { RunApplication(options); });
    }

    private static void RunApplication(CommandLineOptions options)
    {
        var builder = Host.CreateApplicationBuilder();
        SetupLogger(builder);
        SetupOptions(builder, options);
        SetupServices(builder);
        var host = builder.Build();

        var app = host.Services.GetRequiredService<MyClass>();
        app.Execute();
    }

    private static void SetupLogger(HostApplicationBuilder builder)
    {
        builder.Logging.ClearProviders();
        builder.Logging.AddNLog();
    }

    private static void SetupOptions(HostApplicationBuilder builder, CommandLineOptions options)
    {
        var commandLineOptions = new Dictionary<string, string?>();
        if (options.UsersDbHostName != null) commandLineOptions["databases:users:host_name"] = options.UsersDbHostName;
        if (options.GroupsDbHostName != null)
            commandLineOptions["databases:groups:host_name"] = options.GroupsDbHostName;
        builder.Configuration.AddInMemoryCollection(commandLineOptions);

        builder.Services.AddOptions<ApplicationOptions>()
            .Bind(builder.Configuration.GetSection("application"))
            .ValidateDataAnnotations();

        builder.Services.AddOptions<DatabaseOptions>("users")
            .Bind(builder.Configuration.GetSection("databases:users"))
            .ValidateDataAnnotations();

        builder.Services.AddOptions<DatabaseOptions>("groups")
            .Bind(builder.Configuration.GetSection("databases:groups"))
            .ValidateDataAnnotations();
    }

    private static void SetupServices(HostApplicationBuilder builder)
    {
        builder.Services.AddSingleton<MyClass>();
        builder.Services.AddSingleton<UserRepository>(sp =>
        {
            var options = sp.GetRequiredService<IOptionsMonitor<DatabaseOptions>>().Get("users");
            var connectionString = new ConnectionStringBuilder(options).Build();
            var logger = sp.GetRequiredService<ILogger<UserRepository>>();
            return new UserRepository(connectionString, logger);
        });
        builder.Services.AddSingleton<GroupRepository>(sp =>
        {
            var options = sp.GetRequiredService<IOptionsMonitor<DatabaseOptions>>().Get("groups");
            var connectionString = new ConnectionStringBuilder(options).Build();
            var logger = sp.GetRequiredService<ILogger<GroupRepository>>();
            return new GroupRepository(connectionString, logger);
        });
    }
}