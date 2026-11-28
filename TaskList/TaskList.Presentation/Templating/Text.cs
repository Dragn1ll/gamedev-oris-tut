namespace TaskList.Presentation.Templating;

/// <summary>Хранит неизменяемый текст шаблона.</summary>
internal sealed record Text(string Content) : Part;
