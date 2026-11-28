namespace TaskList.Presentation.Templating;

/// <summary>Хранит выражение для подстановки.</summary>
internal sealed record Value(string Expression, int Position) : Part;
