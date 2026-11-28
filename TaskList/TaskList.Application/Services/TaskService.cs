using TaskList.Application.Interfaces;
using TaskList.Application.Models;
using TaskList.Application.Results;
using TaskList.Domain.Entities;

namespace TaskList.Application.Services;

/// <summary>Выполняет сценарии работы со списком задач.</summary>
public sealed class TaskService
{
    private readonly ITaskRepository _repository;

    /// <summary>Создаёт сервис с указанным репозиторием задач.</summary>
    public TaskService(ITaskRepository repository)
    {
        _repository = repository;
    }

    /// <summary>Возвращает данные всех задач в порядке репозитория.</summary>
    public async Task<IReadOnlyList<TaskDetails>> ListAsync(int userId)
    {
        var tasks = await _repository.ListAsync(userId);
        return tasks.Select(ToDetails).ToArray();
    }

    /// <summary>Возвращает данные задачи или null, если задачи нет.</summary>
    public async Task<TaskDetails?> GetByIdAsync(int userId, int id)
    {
        var task = await _repository.GetByIdAsync(userId, id);
        return task is null ? null : ToDetails(task);
    }

    /// <summary>Создаёт задачу и возвращает назначенный репозиторием ID.</summary>
    public async Task<CreateTaskResult> CreateAsync(int userId, string title)
    {
        TaskItem task;
        try
        {
            task = new TaskItem(title);
        }
        catch (ArgumentException)
        {
            return new CreateTaskResult(TaskOperationResult.InvalidTitle, null);
        }

        var id = await _repository.AddAsync(userId, task);
        return new CreateTaskResult(TaskOperationResult.Success, id);
    }

    /// <summary>Проверяет и сохраняет новое название существующей задачи.</summary>
    public async Task<TaskOperationResult> RenameAsync(int userId, int id, string title)
    {
        var task = await _repository.GetByIdAsync(userId, id);
        if (task is null)
            return TaskOperationResult.NotFound;

        try
        {
            task.Rename(title);
        }
        catch (ArgumentException)
        {
            return TaskOperationResult.InvalidTitle;
        }

        return FromRepositoryResult(await _repository.UpdateTitleAsync(userId, id, task.Title));
    }

    /// <summary>Сохраняет отметку о выполнении существующей задачи.</summary>
    public async Task<TaskOperationResult> CompleteAsync(int userId, int id)
    {
        var task = await _repository.GetByIdAsync(userId, id);
        if (task is null)
            return TaskOperationResult.NotFound;

        task.Complete();
        return FromRepositoryResult(await _repository.UpdateCompletionAsync(userId, id, task.IsCompleted));
    }

    /// <summary>Удаляет задачу по ID и сообщает, была ли она найдена.</summary>
    public async Task<TaskOperationResult> DeleteAsync(int userId, int id) =>
        FromRepositoryResult(await _repository.DeleteAsync(userId, id));

    /// <summary>Преобразует сущность в данные для чтения.</summary>
    private static TaskDetails ToDetails(TaskItem task) =>
        new(task.Id, task.Title, task.IsCompleted);

    /// <summary>Преобразует ответ репозитория в результат изменения.</summary>
    private static TaskOperationResult FromRepositoryResult(bool changed) =>
        changed ? TaskOperationResult.Success : TaskOperationResult.NotFound;
}
