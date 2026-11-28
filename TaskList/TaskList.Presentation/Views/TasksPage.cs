using TaskList.Application;

namespace TaskList.Presentation.Views;

/// <summary>Содержит заголовок и задачи для страницы списка.</summary>
internal sealed record TasksPage(string Title, IReadOnlyList<TaskDetails> Tasks)
{
    public bool IsEmpty => Tasks.Count == 0;
}
