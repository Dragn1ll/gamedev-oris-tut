namespace TaskList.Presentation.Routing;

/// <summary>Задаёт источник значения параметра действия.</summary>
[AttributeUsage(AttributeTargets.Parameter)]
public sealed class FromQueryAttribute : Attribute;
