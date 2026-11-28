using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Reflection;
using Npgsql;

namespace TaskList.Infrastructure.Data.Orm;

/// <summary>Хранит сопоставление таблицы и способ восстановления сущности.</summary>
internal sealed class TableMapping<TEntity> where TEntity : class
{
    private readonly Dictionary<string, ColumnMapping<TEntity>> _byProperty;
    private readonly Func<TableMapping<TEntity>, NpgsqlDataReader, TEntity> _restore;

    public string TableName { get; }
    public string? Schema { get; }
    public ColumnMapping<TEntity> Key { get; }
    public IReadOnlyList<ColumnMapping<TEntity>> Columns { get; }
    public IReadOnlyList<ColumnMapping<TEntity>> WritableColumns { get; }

    /// <summary>Сохраняет проверенный маппинг и индексирует колонки по свойствам.</summary>
    private TableMapping(string tableName, string? schema, ColumnMapping<TEntity> key,
        ColumnMapping<TEntity>[] columns, Func<TableMapping<TEntity>, NpgsqlDataReader, TEntity> restore)
    {
        TableName = tableName;
        Schema = schema;
        Key = key;
        Columns = columns;
        WritableColumns = columns.Where(column => column != key).ToArray();
        _byProperty = columns.ToDictionary(column => column.Property.Name, StringComparer.Ordinal);
        _restore = restore;
    }

    /// <summary>Строит маппинг по публичным свойствам и атрибутам сущности.</summary>
    public static TableMapping<TEntity> Create(Func<TableMapping<TEntity>, NpgsqlDataReader, TEntity> restore)
    {
        var type = typeof(TEntity);
        var table = type.GetCustomAttribute<TableAttribute>();
        var columns = type.GetProperties(BindingFlags.Public | BindingFlags.Instance)
            .Where(property => property.GetMethod is { IsPublic: true } &&
                property.GetIndexParameters().Length == 0 &&
                !property.IsDefined(typeof(NotMappedAttribute)))
            .Select(property => new ColumnMapping<TEntity>(
                property.GetCustomAttribute<ColumnAttribute>()?.Name ?? property.Name, property))
            .ToArray();

        var keys = columns.Where(column => column.Property.IsDefined(typeof(KeyAttribute))).ToArray();
        if (keys.Length != 1)
            throw new InvalidOperationException(
                $"У сущности {type.Name} должно быть ровно одно сопоставленное свойство с [Key]. Найдено: {keys.Length}.");

        var key = keys[0];
        if (key.Property.PropertyType != typeof(int))
            throw new InvalidOperationException($"Ключ {type.Name}.{key.Property.Name} должен иметь тип int.");

        var duplicate = columns.GroupBy(column => column.Name, StringComparer.Ordinal)
            .FirstOrDefault(group => group.Count() > 1);
        if (duplicate is not null)
            throw new InvalidOperationException($"Имя колонки «{duplicate.Key}» повторяется в маппинге {type.Name}.");

        return new TableMapping<TEntity>(table?.Name ?? type.Name, table?.Schema, key, columns, restore);
    }

    /// <summary>Находит колонку по имени сопоставленного свойства.</summary>
    public ColumnMapping<TEntity> GetColumn(string propertyName) =>
        _byProperty.TryGetValue(propertyName, out var column)
            ? column
            : throw new ArgumentException($"Свойство «{propertyName}» не сопоставлено с колонкой.", nameof(propertyName));

    /// <summary>Читает значение колонки, связанной со свойством.</summary>
    public TValue ReadValue<TValue>(NpgsqlDataReader row, string propertyName) =>
        row.GetFieldValue<TValue>(row.GetOrdinal(GetColumn(propertyName).Name));

    /// <summary>Восстанавливает сущность из текущей строки результата.</summary>
    public TEntity ReadRow(NpgsqlDataReader row) => _restore(this, row);
}
