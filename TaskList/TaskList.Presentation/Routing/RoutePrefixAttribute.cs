namespace TaskList.Presentation.Routing;

/// <summary>Задаёт общий префикс маршрутов контроллера.</summary>
[AttributeUsage(AttributeTargets.Class, Inherited = false)]
public sealed class RoutePrefixAttribute : Attribute
{
    /// <summary>Сохраняет префикс путей.</summary>
    public RoutePrefixAttribute(string path) => Path = path;

    public string Path { get; }
}
