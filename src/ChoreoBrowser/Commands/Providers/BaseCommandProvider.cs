namespace ChoreoBrowser.Commands.Providers;

public abstract class BaseCommandProvider : ICommandProvider
{
    protected Dictionary<string, Func<CommandProcessor, string[], Task>> CommandExecutors { get; } = new();

    protected void RegisterCommand(string commandName, Func<CommandProcessor, string[], Task> executor)
    {
        CommandExecutors[commandName.ToLower()] = executor;
    }

    public bool CanExecute(Command command)
    {
        return CommandExecutors.ContainsKey(command.Name.ToLower());
    }

    public async Task ExecuteAsync(CommandProcessor commandProcessor, Command command)
    {
        if (CanExecute(command))
        {
            await CommandExecutors[command.Name.ToLower()](commandProcessor, command.Parameters.ToArray());
        }
        else
        {
            throw new InvalidOperationException($"Command '{command.Name}' is not supported by this provider.");
        }
    }
}
