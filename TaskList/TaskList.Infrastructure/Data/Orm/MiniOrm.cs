using Npgsql;

namespace TaskList.Infrastructure.Data.Orm;

/// <summary>Выполняет параметризованные операции по сопоставлению таблицы.</summary>
internal sealed class MiniOrm<TEntity> where TEntity : class
{
    private readonly NpgsqlDataSource _dataSource;
    private readonly TableMapping<TEntity> _mapping;
    private readonly string _table;
    private readonly string _key;
    private readonly string _columns;
    private readonly string _selectSql;

    /// <summary>Подготавливает имена таблицы и колонок из сопоставления.</summary>
    public MiniOrm(NpgsqlDataSource dataSource, TableMapping<TEntity> mapping)
    {
        _dataSource = dataSource;
        _mapping = mapping;
        _table = Quote(mapping.TableName);
        _key = Quote(mapping.KeyColumn);
        _columns = string.Join(", ", mapping.Columns.Select(column => Quote(column.Name)));
        _selectSql = $"SELECT {_key}, {_columns} FROM {_table}";
    }

    /// <summary>Читает записи в порядке первичного ключа.</summary>
    public async Task<IReadOnlyList<TEntity>> ListAsync()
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
    public async Task<TEntity?> GetByIdAsync(int id)
    {
        await using var connection = await _dataSource.OpenConnectionAsync();
        await using var command = new NpgsqlCommand($"{_selectSql} WHERE {_key} = $1", connection);
        AddParameter(command, id);
        await using var reader = await command.ExecuteReaderAsync();
        return await reader.ReadAsync() ? _mapping.ReadRow(reader) : null;
    }

    /// <summary>Вставляет значения сущности и возвращает сгенерированный ключ.</summary>
    public async Task<int> InsertAsync(TEntity entity)
    {
        var placeholders = string.Join(", ", Enumerable.Range(1, _mapping.Columns.Count).Select(index => $"${index}"));
        await using var connection = await _dataSource.OpenConnectionAsync();
        await using var command = new NpgsqlCommand(
            $"INSERT INTO {_table} ({_columns}) VALUES ({placeholders}) RETURNING {_key}", connection);
        foreach (var column in _mapping.Columns)
            AddParameter(command, column.ReadValue(entity));

        return await command.ExecuteScalarAsync() is int id
            ? id
            : throw new InvalidOperationException("Вставка не вернула целочисленный ключ.");
    }

    /// <summary>Обновляет выбранные колонки и сообщает, была ли затронута запись.</summary>
    public async Task<bool> UpdateAsync(int id, params (ColumnMapping<TEntity> Column, object Value)[] changes)
    {
        if (changes.Length == 0 || changes.Any(change => !_mapping.Columns.Contains(change.Column)))
            throw new ArgumentException("Укажи колонки из сопоставления таблицы.", nameof(changes));

        var assignments = string.Join(", ", changes.Select((change, index) =>
            $"{Quote(change.Column.Name)} = ${index + 1}"));
        await using var connection = await _dataSource.OpenConnectionAsync();
        await using var command = new NpgsqlCommand(
            $"UPDATE {_table} SET {assignments} WHERE {_key} = ${changes.Length + 1}", connection);
        foreach (var change in changes)
            AddParameter(command, change.Value);

        AddParameter(command, id);
        return await command.ExecuteNonQueryAsync() > 0;
    }

    /// <summary>Удаляет запись по ключу и возвращает признак удаления.</summary>
    public async Task<bool> DeleteAsync(int id)
    {
        await using var connection = await _dataSource.OpenConnectionAsync();
        await using var command = new NpgsqlCommand($"DELETE FROM {_table} WHERE {_key} = $1", connection);
        AddParameter(command, id);
        return await command.ExecuteNonQueryAsync() > 0;
    }

    /// <summary>Добавляет значение позиционного параметра.</summary>
    private static void AddParameter(NpgsqlCommand command, object value) =>
        command.Parameters.Add(new NpgsqlParameter { Value = value });

    /// <summary>Заключает имя таблицы или колонки в кавычки PostgreSQL.</summary>
    private static string Quote(string identifier) => "\"" + identifier.Replace("\"", "\"\"") + "\"";
}
