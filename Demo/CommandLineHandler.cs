using System.CommandLine;

namespace Demo;

public sealed class CommandLineOptions
{
    public string? UsersDbHostName { get; init; }
    public string? GroupsDbHostName { get; init; }
}

public sealed class CommandLineHandler(string[] args)
{
    private static readonly Option<string> UsersDb = new("--user-db")
    {
        Description = "users database host name",
        Required = false
    };

    private static readonly Option<string> GroupsDb = new("--groups-db")
    {
        Description = "groups database host name",
        Required = false
    };

    public void Execute(Action<CommandLineOptions> action)
    {
        var rootCommand = new RootCommand("demo application")
        {
            UsersDb,
            GroupsDb
        };
        rootCommand.SetAction(parseResult =>
        {
            var commandLineOptions = new CommandLineOptions
            {
                UsersDbHostName = parseResult.GetValue(UsersDb),
                GroupsDbHostName = parseResult.GetValue(GroupsDb)
            };
            action(commandLineOptions);
        });
        rootCommand.Parse(args).Invoke();
    }
}