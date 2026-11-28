namespace TaskList.Application;

/// <summary>Содержит данные задачи для чтения.</summary>
public sealed record TaskDetails(int Id, string Title, bool IsCompleted);
