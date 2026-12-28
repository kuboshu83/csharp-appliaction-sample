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
        var builder = Host.CreateApplicationBuilder(args);
        // Logの設定
        builder.Logging.ClearProviders();
        builder.Logging.AddNLog();

        // 設定ファイル読み込み
        builder.Services.AddOptions<ApplicationOptions>()
            .Bind(builder.Configuration.GetSection("Application"))
            .Validate(
                options => !string.IsNullOrEmpty(options.Name),
                "name cannot be null or empty"
            )
            .ValidateOnStart();

        builder.Services.AddOptions<DatabaseOptions>("users")
            .Bind(builder.Configuration.GetSection("databases:users"))
            .Validate(
                options => !string.IsNullOrEmpty(options.Host),
                "host name cannot be null or empty"
            )
            .Validate(
                options => !string.IsNullOrEmpty(options.DbName),
                "database name cannot be null or empty"
            )
            .Validate(
                options => options.Timeout > 0,
                "timeout must be greater than zero"
            )
            .ValidateOnStart();

        builder.Services.AddOptions<DatabaseOptions>("groups")
            .Bind(builder.Configuration.GetSection("databases:groups"))
            .Validate(
                options => !string.IsNullOrEmpty(options.Host),
                "host name cannot be null or empty"
            )
            .Validate(
                options => !string.IsNullOrEmpty(options.DbName),
                "database name cannot be null or empty"
            )
            .Validate(
                options => options.Timeout > 0,
                "timeout must be greater than zero"
            )
            .ValidateOnStart();

        builder.Services.AddSingleton<MyClass>();
        builder.Services.AddSingleton<UserRepository>(sp =>
        {
            var options = sp.GetRequiredService<IOptionsMonitor<DatabaseOptions>>();
            var connectionString = new ConnectionStringBuilder(options.Get("users")).Build();
            var logger = sp.GetRequiredService<ILogger<UserRepository>>();
            return new UserRepository(connectionString, logger);
        });
        builder.Services.AddSingleton<GroupRepository>(sp =>
        {
            var options = sp.GetRequiredService<IOptionsMonitor<DatabaseOptions>>();
            var connectionString = new ConnectionStringBuilder(options.Get("groups")).Build();
            var logger = sp.GetRequiredService<ILogger<GroupRepository>>();
            return new GroupRepository(connectionString, logger);
        });
        var host = builder.Build();

        var app = host.Services.GetRequiredService<MyClass>();
        app.Execute();
        var userRepository = host.Services.GetRequiredService<UserRepository>();
        userRepository.Save();
        var groupRepository = host.Services.GetRequiredService<GroupRepository>();
        groupRepository.Save();
    }
}