using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using NLog.Extensions.Logging;

namespace Demo;

internal class Program
{
    private static void Main(string[] args)
    {
        var builder = Host.CreateApplicationBuilder(args);
        builder.Logging.ClearProviders();
        builder.Logging.AddNLog();
        builder.Services.AddSingleton<MyClass>();
        var host = builder.Build();

        var app = host.Services.GetRequiredService<MyClass>();
        app.Execute();
    }
}

public sealed class MyClass
{
    private readonly ILogger _logger;

    public MyClass(ILogger<MyClass> logger)
    {
        _logger = logger;
    }

    public void Execute()
    {
        _logger.LogInformation("Hello, C#!");
    }
}