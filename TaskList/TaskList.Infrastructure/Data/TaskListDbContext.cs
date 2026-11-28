using Npgsql;
using TaskList.Domain.Entities;
using TaskList.Infrastructure.Data.Orm;

namespace TaskList.Infrastructure.Data;

/// <summary>Владеет источником соединений и предоставляет набор задач.</summary>
internal sealed class TaskListDbContext : IAsyncDisposable
{
    private readonly NpgsqlDataSource _dataSource;

    public MiniDbSet<TaskItem> Tasks { get; }

    /// <summary>Создаёт источник соединений и настраивает набор задач.</summary>
    public TaskListDbContext(string connectionString)
    {
        var mapping = TableMapping<TaskItem>.Create((table, row) => TaskItem.Restore(
            table.ReadValue<int>(row, nameof(TaskItem.Id)),
            table.ReadValue<string>(row, nameof(TaskItem.Title)),
            table.ReadValue<bool>(row, nameof(TaskItem.IsCompleted))));

        _dataSource = NpgsqlDataSource.Create(connectionString);
        Tasks = new MiniDbSet<TaskItem>(_dataSource, mapping, "OwnerId");
    }

    /// <summary>Асинхронно освобождает источник соединений PostgreSQL.</summary>
    public ValueTask DisposeAsync() => _dataSource.DisposeAsync();
}
