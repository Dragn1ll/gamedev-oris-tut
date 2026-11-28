using TaskList.Application.Interfaces;
using TaskList.Domain.Entities;

namespace TaskList.Infrastructure.Data.Repositories;

/// <summary>Хранит задачи в PostgreSQL через мини-ORM.</summary>
public sealed class TaskItemRepository : ITaskRepository, IAsyncDisposable
{
    private readonly TaskListDbContext _context;

    /// <summary>Настраивает доступ к PostgreSQL по строке подключения.</summary>
    public TaskItemRepository(string connectionString)
    {
        _context = new TaskListDbContext(connectionString);
    }

    /// <summary>Возвращает задачи в порядке ID.</summary>
    public Task<IReadOnlyList<TaskItem>> ListAsync(int userId) => _context.Tasks.ToListAsync(userId);

    /// <summary>Возвращает отдельный экземпляр задачи или null.</summary>
    public Task<TaskItem?> GetByIdAsync(int userId, int id) => _context.Tasks.FindAsync(userId, id);

    /// <summary>Вставляет задачу и возвращает ID, назначенный PostgreSQL.</summary>
    public Task<int> AddAsync(int userId, TaskItem task) => _context.Tasks.AddAsync(userId, task);

    /// <summary>Обновляет только название существующей задачи.</summary>
    public Task<bool> UpdateTitleAsync(int userId, int id, string title) =>
        _context.Tasks.UpdateAsync(userId, id, (nameof(TaskItem.Title), new TaskItem(title).Title));

    /// <summary>Обновляет только статус существующей задачи.</summary>
    public Task<bool> UpdateCompletionAsync(int userId, int id, bool isCompleted) =>
        _context.Tasks.UpdateAsync(userId, id, (nameof(TaskItem.IsCompleted), isCompleted));

    /// <summary>Удаляет задачу и возвращает признак удаления.</summary>
    public Task<bool> DeleteAsync(int userId, int id) => _context.Tasks.RemoveAsync(userId, id);

    /// <summary>Освобождает источник соединений PostgreSQL.</summary>
    public ValueTask DisposeAsync() => _context.DisposeAsync();
}
