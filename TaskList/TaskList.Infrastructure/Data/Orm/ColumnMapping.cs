using System.Reflection;

namespace TaskList.Infrastructure.Data.Orm;

/// <summary>Связывает имя колонки со свойством сущности.</summary>
internal sealed record ColumnMapping<TEntity>(string Name, PropertyInfo Property)
{
    /// <summary>Читает значение свойства из сущности.</summary>
    public object? ReadValue(TEntity entity) => Property.GetValue(entity);
}
