namespace BlazorHybrid.Services;

public class TodoService
{
    private readonly List<TodoItem> _items = [];

    public IReadOnlyList<TodoItem> Items => _items.AsReadOnly();

    public void Add(string title)
    {
        if (string.IsNullOrWhiteSpace(title))
            return;
        _items.Add(new TodoItem { Title = title.Trim() });
    }

    public void Toggle(TodoItem item) => item.IsDone = !item.IsDone;

    public int PendingCount => _items.Count(i => !i.IsDone);
}
