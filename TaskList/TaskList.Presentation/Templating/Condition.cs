namespace TaskList.Presentation.Templating;

/// <summary>Хранит условие и его тело.</summary>
internal sealed record Condition(string Expression, int Position, List<Part> Body) : Part;
