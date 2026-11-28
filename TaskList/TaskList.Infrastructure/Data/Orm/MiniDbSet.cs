using Npgsql;

namespace TaskList.Infrastructure.Data.Orm;

/// <summary>Представляет набор сущностей, сохранённых в таблице PostgreSQL.</summary>
internal sealed class MiniDbSet<TEntity> where TEntity : class
{
    private readonly NpgsqlDataSource _dataSource;
    private readonly TableMapping<TEntity> _mapping;
    private readonly string _table;
    private readonly string _key;
    private readonly string _insertSql;
    private readonly string _selectSql;

    /// <summary>Подготавливает имена таблицы и колонок из сопоставления.</summary>
    public MiniDbSet(NpgsqlDataSource dataSource, TableMapping<TEntity> mapping)
    {
        _dataSource = dataSource;
        _mapping = mapping;
        _table = mapping.Schema is { } schema
            ? $"{Quote(schema)}.{Quote(mapping.TableName)}"
            : Quote(mapping.TableName);
        _key = Quote(mapping.Key.Name);
        var columns = string.Join(", ", mapping.Columns.Select(column => Quote(column.Name)));
        _selectSql = $"SELECT {columns} FROM {_table}";

        var writable = mapping.WritableColumns;
        var insertColumns = string.Join(", ", writable.Select(column => Quote(column.Name)));
        var placeholders = string.Join(", ", Enumerable.Range(1, writable.Count).Select(index => $"${index}"));
        _insertSql = writable.Count == 0
            ? $"INSERT INTO {_table} DEFAULT VALUES RETURNING {_key}"
            : $"INSERT INTO {_table} ({insertColumns}) VALUES ({placeholders}) RETURNING {_key}";
    }

    /// <summary>Читает записи в порядке первичного ключа.</summary>
    public async Task<IReadOnlyList<TEntity>> ToListAsync()
    {
        await using var connection = await _dataSource.OpenConnectionAsync();
        await using var command = new NpgsqlCommand($"{_selectSql} ORDER BY {_key}", connection);
        await using var reader = await command.ExecuteReaderAsync();
        var entities = new List<TEntity>();
        while (await reader.ReadAsync())
            entities.Add(_mapping.ReadRow(reader));

        return entities;
    }

    /// <summary>Читает запись по ключу или возвращает null.</summary>
    public async Task<TEntity?> FindAsync(int id)
    {
        await using var connection = await _dataSource.OpenConnectionAsync();
        await using var command = new NpgsqlCommand($"{_selectSql} WHERE {_key} = $1", connection);
        AddParameter(command, id);
        await using var reader = await command.ExecuteReaderAsync();
        return await reader.ReadAsync() ? _mapping.ReadRow(reader) : null;
    }

    /// <summary>Вставляет значения сущности и возвращает сгенерированный ключ.</summary>
    public async Task<int> AddAsync(TEntity entity)
    {
        await using var connection = await _dataSource.OpenConnectionAsync();
        await using var command = new NpgsqlCommand(_insertSql, connection);
        foreach (var column in _mapping.WritableColumns)
            AddParameter(command, column.ReadValue(entity));

        return await command.ExecuteScalarAsync() is int id
            ? id
            : throw new InvalidOperationException("Вставка не вернула целочисленный ключ.");
    }

    /// <summary>Обновляет выбранные колонки и сообщает, была ли затронута запись.</summary>
    public async Task<bool> UpdateAsync(int id, params (string PropertyName, object? Value)[] changes)
    {
        if (changes.Length == 0)
            throw new ArgumentException("Укажи хотя бы одно свойство для обновления.", nameof(changes));

        var columns = changes.Select(change => _mapping.GetColumn(change.PropertyName)).ToArray();
        if (columns.Contains(_mapping.Key))
            throw new ArgumentException("Первичный ключ нельзя обновить.", nameof(changes));

        var assignments = string.Join(", ", columns.Select((column, index) =>
            $"{Quote(column.Name)} = ${index + 1}"));
        await using var connection = await _dataSource.OpenConnectionAsync();
        await using var command = new NpgsqlCommand(
            $"UPDATE {_table} SET {assignments} WHERE {_key} = ${changes.Length + 1}", connection);
        foreach (var change in changes)
            AddParameter(command, change.Value);

        AddParameter(command, id);
        return await command.ExecuteNonQueryAsync() > 0;
    }

    /// <summary>Удаляет запись по ключу и возвращает признак удаления.</summary>
    public async Task<bool> RemoveAsync(int id)
    {
        await using var connection = await _dataSource.OpenConnectionAsync();
        await using var command = new NpgsqlCommand($"DELETE FROM {_table} WHERE {_key} = $1", connection);
        AddParameter(command, id);
        return await command.ExecuteNonQueryAsync() > 0;
    }

    /// <summary>Добавляет значение позиционного параметра.</summary>
    private static void AddParameter(NpgsqlCommand command, object? value) =>
        command.Parameters.Add(new NpgsqlParameter { Value = value ?? DBNull.Value });

    /// <summary>Заключает имя таблицы или колонки в кавычки PostgreSQL.</summary>
    private static string Quote(string identifier) => "\"" + identifier.Replace("\"", "\"\"") + "\"";
}
