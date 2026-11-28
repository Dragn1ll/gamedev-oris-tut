using Npgsql;

namespace TaskList.Infrastructure.Orm;

/// <summary>Описывает таблицу, первичный ключ и восстановление сущности из строки.</summary>
internal sealed record TableMapping<TEntity>(
    string TableName,
    string KeyColumn,
    IReadOnlyList<ColumnMapping<TEntity>> Columns,
    Func<NpgsqlDataReader, TEntity> ReadRow)
    where TEntity : class;
