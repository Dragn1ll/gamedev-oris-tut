namespace TaskList.Presentation.Templating;

/// <summary>Хранит выражение коллекции и тело цикла.</summary>
internal sealed record Loop(string Variable, string Expression, int Position, List<Part> Body) : Part;
