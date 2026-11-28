namespace TaskList.Application.Results;

/// <summary>Содержит результат создания задачи и её ID при успехе.</summary>
public sealed record CreateTaskResult(TaskOperationResult Status, int? Id);
