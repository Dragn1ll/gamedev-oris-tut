namespace TaskList.Application;

/// <summary>Описывает результат изменения списка задач.</summary>
public enum TaskOperationResult
{
    Success,
    NotFound,
    InvalidTitle
}
