namespace TodoList.Models;

public class TodoItem
{
    public string Title { get; set; } = string.Empty;
    public bool IsSelected { get; set; } = false;
}