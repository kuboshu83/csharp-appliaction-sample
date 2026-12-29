using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Demo;

public sealed class MyClass(
    UserRepository userRepository,
    GroupRepository groupRepository,
    IOptions<ApplicationOptions> options,
    ILogger<MyClass> logger)
{
    private readonly GroupRepository _groupRepository = groupRepository;
    private readonly ILogger _logger = logger;
    private readonly IOptions<ApplicationOptions> _options = options;
    private readonly UserRepository _userRepository = userRepository;

    public void Execute()
    {
        var name = _options.Value.Name;
        _userRepository.Save();
        _groupRepository.Save();
        _logger.LogInformation("Hello, {Name}!", name);
    }
}