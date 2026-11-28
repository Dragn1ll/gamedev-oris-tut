using Npgsql;
using TaskList.Application.Interfaces;
using TaskList.Domain.Entities;
using TaskList.Infrastructure.Data.Orm;

namespace TaskList.Infrastructure.Data.Repositories;

/// <summary>Хранит задачи в PostgreSQL через мини-ORM.</summary>
public sealed class PostgresTaskRepository : ITaskRepository, IAsyncDisposable
{
    private const string IdColumn = "id";
    private static readonly ColumnMapping<TaskItem> TitleColumn = new("title", task => task.Title);
    private static readonly ColumnMapping<TaskItem> CompletionColumn = new("is_completed", task => task.IsCompleted);
    private static readonly TableMapping<TaskItem> Mapping = new(
        "tasks", IdColumn, [TitleColumn, CompletionColumn],
        row => TaskItem.Restore(
            row.GetInt32(row.GetOrdinal(IdColumn)),
            row.GetString(row.GetOrdinal(TitleColumn.Name)),
            row.GetBoolean(row.GetOrdinal(CompletionColumn.Name))));

    private readonly NpgsqlDataSource _dataSource;
    private readonly MiniOrm<TaskItem> _orm;

    /// <summary>Настраивает доступ к PostgreSQL по строке подключения.</summary>
    public PostgresTaskRepository(string connectionString)
    {
        _dataSource = NpgsqlDataSource.Create(connectionString);
        _orm = new MiniOrm<TaskItem>(_dataSource, Mapping);
    }

    /// <summary>Возвращает задачи в порядке ID.</summary>
    public Task<IReadOnlyList<TaskItem>> ListAsync() => _orm.ListAsync();

    /// <summary>Возвращает отдельный экземпляр задачи или null.</summary>
    public Task<TaskItem?> GetByIdAsync(int id) => _orm.GetByIdAsync(id);

    /// <summary>Вставляет задачу и возвращает ID, назначенный PostgreSQL.</summary>
    public Task<int> AddAsync(TaskItem task) => _orm.InsertAsync(task);

    /// <summary>Обновляет только название существующей задачи.</summary>
    public Task<bool> UpdateTitleAsync(int id, string title) =>
        _orm.UpdateAsync(id, (TitleColumn, new TaskItem(title).Title));

    /// <summary>Обновляет только статус существующей задачи.</summary>
    public Task<bool> UpdateCompletionAsync(int id, bool isCompleted) =>
        _orm.UpdateAsync(id, (CompletionColumn, isCompleted));

    /// <summary>Удаляет задачу и возвращает признак удаления.</summary>
    public Task<bool> DeleteAsync(int id) => _orm.DeleteAsync(id);

    /// <summary>Освобождает источник соединений PostgreSQL.</summary>
    public ValueTask DisposeAsync() => _dataSource.DisposeAsync();
}
