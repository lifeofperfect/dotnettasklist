namespace GuessingGAMEnet;

public class TaskItem
{
    public int Id { get; set; }
    public string Description { get; set; } = "";
    public string Status { get; set; } = TaskStatus.Todo;
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}

public static class TaskStatus
{
    public const string Todo = "todo";
    public const string InProgress = "in-progress";
    public const string Done = "done";
}