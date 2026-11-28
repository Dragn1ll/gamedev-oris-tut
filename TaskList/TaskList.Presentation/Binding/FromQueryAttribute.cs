namespace TaskList.Presentation.Binding;

/// <summary>Задаёт источник значения параметра действия.</summary>
[AttributeUsage(AttributeTargets.Parameter)]
public sealed class FromQueryAttribute : Attribute;
