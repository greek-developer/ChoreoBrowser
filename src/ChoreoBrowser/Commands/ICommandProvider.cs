namespace ChoreoBrowser.Commands;

public interface ICommandProvider
{
    public bool CanExecute(Command command);


    public Task ExecuteAsync(CommandProcessor commandProcessor, Command command);

}
