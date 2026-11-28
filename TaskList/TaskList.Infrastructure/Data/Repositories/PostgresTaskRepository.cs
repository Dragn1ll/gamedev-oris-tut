using TaskList.Application.Interfaces;
using TaskList.Domain.Entities;

namespace TaskList.Infrastructure.Data.Repositories;

/// <summary>Хранит задачи в PostgreSQL через мини-ORM.</summary>
public sealed class PostgresTaskRepository : ITaskRepository, IAsyncDisposable
{
    private readonly TaskListDbContext _context;

    /// <summary>Настраивает доступ к PostgreSQL по строке подключения.</summary>
    public PostgresTaskRepository(string connectionString)
    {
        _context = new TaskListDbContext(connectionString);
    }

    /// <summary>Возвращает задачи в порядке ID.</summary>
    public Task<IReadOnlyList<TaskItem>> ListAsync() => _context.Tasks.ToListAsync();

    /// <summary>Возвращает отдельный экземпляр задачи или null.</summary>
    public Task<TaskItem?> GetByIdAsync(int id) => _context.Tasks.FindAsync(id);

    /// <summary>Вставляет задачу и возвращает ID, назначенный PostgreSQL.</summary>
    public Task<int> AddAsync(TaskItem task) => _context.Tasks.AddAsync(task);

    /// <summary>Обновляет только название существующей задачи.</summary>
    public Task<bool> UpdateTitleAsync(int id, string title) =>
        _context.Tasks.UpdateAsync(id, (nameof(TaskItem.Title), new TaskItem(title).Title));

    /// <summary>Обновляет только статус существующей задачи.</summary>
    public Task<bool> UpdateCompletionAsync(int id, bool isCompleted) =>
        _context.Tasks.UpdateAsync(id, (nameof(TaskItem.IsCompleted), isCompleted));

    /// <summary>Удаляет задачу и возвращает признак удаления.</summary>
    public Task<bool> DeleteAsync(int id) => _context.Tasks.RemoveAsync(id);

    /// <summary>Освобождает источник соединений PostgreSQL.</summary>
    public ValueTask DisposeAsync() => _context.DisposeAsync();
}
