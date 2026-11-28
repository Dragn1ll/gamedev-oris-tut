namespace TaskList.Presentation.Templating;

/// <summary>Хранит переменную и ссылку на внешнюю область видимости.</summary>
internal sealed record Scope(string Name, object? Value, Scope? Parent);
