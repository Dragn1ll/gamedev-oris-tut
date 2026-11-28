namespace TaskList.Infrastructure.Data.Orm;

/// <summary>Связывает колонку с функцией чтения значения из сущности.</summary>
internal sealed record ColumnMapping<TEntity>(string Name, Func<TEntity, object> ReadValue);
