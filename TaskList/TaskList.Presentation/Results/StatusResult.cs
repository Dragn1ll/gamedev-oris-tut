namespace TaskList.Presentation.Results;

/// <summary>Задаёт статус и короткое сообщение.</summary>
public sealed record StatusResult(int StatusCode, string Message) : ActionResult;
