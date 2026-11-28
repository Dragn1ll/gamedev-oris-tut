using TaskList.Application.Models;

namespace TaskList.Presentation.ViewModels;

/// <summary>Содержит заголовок и задачи для страницы списка.</summary>
internal sealed record TasksPage(string Title, IReadOnlyList<TaskDetails> Tasks)
{
    public bool IsEmpty => Tasks.Count == 0;
}
