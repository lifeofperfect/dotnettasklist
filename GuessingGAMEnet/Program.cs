
using System.Text.Json;
using GuessingGAMEnet;
using TaskStatus = System.Threading.Tasks.TaskStatus;

const string filePath = "task.json";

var options = new JsonSerializerOptions()
{
    WriteIndented = true,
    PropertyNamingPolicy = JsonNamingPolicy.CamelCase
};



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
        AddTask(args);
        break;
    case "update":
        UpdateTask(args);
        break;
    case "delete":
        DeleteTask(args);
        break;
    default:
        Console.WriteLine($"Unknown command: {command}");
        break;
}

void AddTask(string[] input)
{
    if (input.Length < 2 || string.IsNullOrEmpty(input[1]))
    {
        PrintError("\"Usage: task-cli add \\\"<description>\\\"\"");
        return;
    }

    var tasks = LoadTask();
    int newId = tasks.Count == 0 ? 1 : tasks.Max(x => x.Id) + 1;

    var task = new TaskItem
    {
        Id = newId,
        CreatedAt = DateTime.Now,
        Description = input[1],
        UpdatedAt = DateTime.Now
    };

    tasks.Add(task);

    SaveTask(tasks);
    Console.WriteLine($"Task added successfully (ID: {task.Id})");
}

void UpdateTask(string[] input)
{
    if (input.Length < 3 || string.IsNullOrWhiteSpace(input[2]))
    {
        PrintError("Usage: task-cli update <id> \"<new description>\"");
        return;
    }

    var tasks = LoadTask();
    var task = FindATask(tasks, input[1]);

    if (task is null) return;

    task.Description = input[2].Trim();
    task.UpdatedAt = DateTime.Now;
    SaveTask(tasks);

    Console.WriteLine($"Task {task.Id} updated successfully");

}

void DeleteTask(string[] input)
{
    if (input.Length < 2)
    {
        PrintError("Usage: task-cli delete <id>");
        return;
    }

    var tasks = LoadTask();
    var task = FindATask(tasks, input[1]);

    if (task is null) return;

    tasks.Remove(task);

    SaveTask(tasks);
    Console.WriteLine($"Task {task.Id} deleted successfully");
}





TaskItem? FindATask(List<TaskItem> tasks, string textId)
{
    if (!int.TryParse(textId, out int id))
    {
        PrintError($"{textId} is not a valid task ID");
        return null;
    }

    var task = tasks.FirstOrDefault(x => x.Id == id);

    return task ?? null;
}

List<TaskItem> LoadTask()
{
    if (!File.Exists(filePath))
    {
        return new List<TaskItem>();
    }

    string json = File.ReadAllText(filePath);

    if (string.IsNullOrEmpty(json))
    {
        return new List<TaskItem>();
    }

    return JsonSerializer.Deserialize<List<TaskItem>>(json, options) ?? new List<TaskItem>();
}

void SaveTask(List<TaskItem> tasks)
{
    string json = JsonSerializer.Serialize(tasks, options);
    File.WriteAllText(filePath, json);
}

void PrintError(string message)
{
    Console.Error.WriteLine($"Error: {message}");
    Environment.ExitCode = 1;
}

void PrintUsage()
{
    Console.WriteLine("""
                      Usage: task-cli <command> [arguments]
                      
                      Commands:
                        add "<description>"           Add a new task
                        update <id> "<description>"   Change a task's description
                        delete <id>                   Delete a task
                        mark-in-progress <id>         Mark a task as in progress
                        mark-done <id>                Mark a task as done
                        list [todo|in-progress|done]  List tasks, optionally by status
                        help                          Show this message
                      """);
}
