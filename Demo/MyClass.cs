using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Demo;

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