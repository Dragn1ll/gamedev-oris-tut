namespace TaskList.Application.Results;

/// <summary>Описывает результат изменения списка задач.</summary>
public enum TaskOperationResult
{
    Success,
    NotFound,
    InvalidTitle
}
