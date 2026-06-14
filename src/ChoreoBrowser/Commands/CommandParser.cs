
namespace ChoreoBrowser.Commands;

public static class CommandParser
{
    public static Command[] StringArrayToCommands(string[] lines)
    {
        // TODO: refactor this to use a stack/queue with peak() for better readability.
        var commands = new List<Command>();

        int lineIndex = 0;

        while (lineIndex < lines.Length)
        {
            var line = lines[lineIndex];

            if (line.StartsWith("//)"))
            {
                lineIndex++;
                continue;
            }

            var command = new Command();

            var lineParts = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);

            command.Name = lineParts[0];

            foreach (var linePart in lineParts.Skip(1))
            {
                command.Parameters.Add(linePart);
            }

            lineIndex++;
            while (lineIndex < lines.Length)
            {
                if (!lines[lineIndex].StartsWith("  "))
                {
                    break;
                }

                command.Parameters.AddRange(lines[lineIndex].Trim());
                lineIndex++;
            }
            commands.Add(command);
        }

        return commands.ToArray();
    }
}