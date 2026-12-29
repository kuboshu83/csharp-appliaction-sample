using System.CommandLine;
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
        var rootCommand = new RootCommand("application for demo");
        var usersDb = new Option<string>("--user_db")
        {
            Description = "users database host name",
            Required = false
        };
        rootCommand.Options.Add(usersDb);
        rootCommand.SetAction(parseResult =>
        {
            var dbName = parseResult.GetValue(usersDb);
            RunApplication(dbName);
        });
        var parseResult = rootCommand.Parse(args).Invoke();
    }

    private static void RunApplication(string? dbName)
    {
        var builder = Host.CreateApplicationBuilder();
        SetupLogger(builder);
        SetupOptions(builder, dbName);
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

    private static void SetupOptions(HostApplicationBuilder builder, string? dbName)
    {
        var commandLineOptions = new Dictionary<string, string?>();
        if (dbName != null) commandLineOptions["databases:users:host_name"] = dbName;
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