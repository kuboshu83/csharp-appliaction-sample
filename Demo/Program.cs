namespace Demo;

internal class Program
{
    private static void Main(string[] args)
    {
        var commandLineHandler = new CommandLineHandler(args);
        commandLineHandler.Execute(options => RunApplication(options));
    }

    private static void RunApplication(CommandLineOptions options)
    {
        new GenericHostHandler().Run(options);
    }
}