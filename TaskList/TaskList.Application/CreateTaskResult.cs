namespace TaskList.Application;

/// <summary>Содержит результат создания задачи и её ID при успехе.</summary>
public sealed record CreateTaskResult(TaskOperationResult Status, int? Id);
