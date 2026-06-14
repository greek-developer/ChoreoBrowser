namespace ChoreoBrowser.Commands;

public class CommandProcessor
{
    private List<ICommandProvider> CommandProviders { get; } = new();
    

    public CommandProcessor(IEnumerable<ICommandProvider> commandProviders)
    {
        CommandProviders.AddRange(commandProviders);
    }

    public async Task ExecuteAsync(Command command)
    {
        var provider = CommandProviders.FirstOrDefault(p => p.CanExecute(command));

        if (provider == null)
        {
            throw new InvalidOperationException($"'{command.Name}': No provider found to execute command.");
        }
        Console.WriteLine($"Executing: {provider.GetType().Name}.{command.Name}({string.Join(", ", command.Parameters)})");
        await provider.ExecuteAsync(this, command);
    }
    
    public async Task ExecuteAsync(IEnumerable<Command> commands)
    {
        foreach (var command in commands)
        {
            await ExecuteAsync(command);
        }
    }
}
