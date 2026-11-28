namespace TaskList.Presentation.Routing;

/// <summary>Связывает метод контроллера с HTTP-методом и путём.</summary>
[AttributeUsage(AttributeTargets.Method, AllowMultiple = true, Inherited = false)]
public sealed class RouteAttribute : Attribute
{
    /// <summary>Задаёт HTTP-метод и путь маршрута.</summary>
    public RouteAttribute(string method, string path)
    {
        Method = method;
        Path = path;
    }

    public string Method { get; }
    public string Path { get; }
}
