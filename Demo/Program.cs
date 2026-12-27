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


        builder.Services.AddSingleton<MyClass>();
        var host = builder.Build();

        var app = host.Services.GetRequiredService<MyClass>();
        app.Execute();
    }
}

public sealed class MyClass
{
    private readonly ILogger _logger;
    private readonly IOptions<ApplicationOptions> _options;

    public MyClass(IOptions<ApplicationOptions> options, ILogger<MyClass> logger)
    {
        _logger = logger;
        _options = options;
    }

    public void Execute()
    {
        var name = _options.Value.Name;
        _logger.LogInformation("Hello, {Name}!", name);
    }
}