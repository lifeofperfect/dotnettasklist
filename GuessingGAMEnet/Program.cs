if (args.Length == 0)
{
    Console.WriteLine("Usage: task-cli <command> [arguments]");
    return;
}

string command = args[0];

switch (command)
{
    case "add":
        if (args.Length < 2)
        {
            Console.WriteLine("Error: Please provide a task description");
        }
        string description = args[1];
        Console.WriteLine($"Adding: {description}");
        break;
    case "list":
        Console.WriteLine("Listing all tasks");
        break;
    default:
        Console.WriteLine($"Unknown command: {command}");
        break;
}
