using TaskList.Application.Interfaces;
using TaskList.Domain.Entities;

namespace TaskList.Infrastructure.Data.Repositories;

/// <summary>Хранит задачи в памяти и выдаёт отдельные экземпляры для чтения.</summary>
public sealed class InMemoryTaskRepository : ITaskRepository
{
    private readonly Lock _lock = new();
    private readonly Dictionary<int, TaskItem> _tasks = new();
    private int _lastId;

    /// <summary>Возвращает копии задач в порядке ID.</summary>
    public Task<IReadOnlyList<TaskItem>> ListAsync()
    {
        lock (_lock)
            return Task.FromResult<IReadOnlyList<TaskItem>>(_tasks.OrderBy(pair => pair.Key)
                .Select(pair => Copy(pair.Value)).ToArray());
    }

    /// <summary>Возвращает копию задачи или null, если записи нет.</summary>
    public Task<TaskItem?> GetByIdAsync(int id)
    {
        lock (_lock)
            return Task.FromResult(_tasks.TryGetValue(id, out var task) ? Copy(task) : null);
    }

    /// <summary>Сохраняет копию задачи под новым ID.</summary>
    public Task<int> AddAsync(TaskItem task)
    {
        lock (_lock)
        {
            var id = checked(_lastId + 1);
            _tasks.Add(id, TaskItem.Restore(id, task.Title, task.IsCompleted));
            _lastId = id;
            return Task.FromResult(id);
        }
    }

    /// <summary>Меняет только название существующей задачи.</summary>
    public Task<bool> UpdateTitleAsync(int id, string title)
    {
        lock (_lock)
        {
            if (!_tasks.TryGetValue(id, out var task))
                return Task.FromResult(false);

            task.Rename(title);
            return Task.FromResult(true);
        }
    }

    /// <summary>Меняет только статус существующей задачи.</summary>
    public Task<bool> UpdateCompletionAsync(int id, bool isCompleted)
    {
        lock (_lock)
        {
            if (!_tasks.TryGetValue(id, out var task))
                return Task.FromResult(false);

            _tasks[id] = TaskItem.Restore(id, task.Title, isCompleted);
            return Task.FromResult(true);
        }
    }

    /// <summary>Удаляет задачу и возвращает признак удаления.</summary>
    public Task<bool> DeleteAsync(int id)
    {
        lock (_lock)
            return Task.FromResult(_tasks.Remove(id));
    }

    /// <summary>Создаёт отдельный экземпляр сохранённой задачи.</summary>
    private static TaskItem Copy(TaskItem task) => TaskItem.Restore(task.Id, task.Title, task.IsCompleted);
}
