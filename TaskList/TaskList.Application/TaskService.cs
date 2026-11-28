using TaskList.Domain;

namespace TaskList.Application;

/// <summary>Выполняет сценарии работы со списком задач.</summary>
public sealed class TaskService
{
    private readonly ITaskRepository repository;

    /// <summary>Создаёт сервис с указанным репозиторием задач.</summary>
    public TaskService(ITaskRepository repository)
    {
        this.repository = repository;
    }

    /// <summary>Возвращает данные всех задач в порядке репозитория.</summary>
    public async Task<IReadOnlyList<TaskDetails>> ListAsync()
    {
        var tasks = await repository.ListAsync();
        return tasks.Select(ToDetails).ToArray();
    }

    /// <summary>Возвращает данные задачи или null, если задачи нет.</summary>
    public async Task<TaskDetails?> GetByIdAsync(int id)
    {
        var task = await repository.GetByIdAsync(id);
        return task is null ? null : ToDetails(task);
    }

    /// <summary>Создаёт задачу и возвращает назначенный репозиторием ID.</summary>
    public async Task<CreateTaskResult> CreateAsync(string title)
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

        int id = await repository.AddAsync(task);
        return new CreateTaskResult(TaskOperationResult.Success, id);
    }

    /// <summary>Проверяет и сохраняет новое название существующей задачи.</summary>
    public async Task<TaskOperationResult> RenameAsync(int id, string title)
    {
        var task = await repository.GetByIdAsync(id);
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

        return FromRepositoryResult(await repository.UpdateTitleAsync(id, task.Title));
    }

    /// <summary>Сохраняет отметку о выполнении существующей задачи.</summary>
    public async Task<TaskOperationResult> CompleteAsync(int id)
    {
        var task = await repository.GetByIdAsync(id);
        if (task is null)
            return TaskOperationResult.NotFound;

        task.Complete();
        return FromRepositoryResult(await repository.UpdateCompletionAsync(id, task.IsCompleted));
    }

    /// <summary>Удаляет задачу по ID и сообщает, была ли она найдена.</summary>
    public async Task<TaskOperationResult> DeleteAsync(int id) =>
        FromRepositoryResult(await repository.DeleteAsync(id));

    /// <summary>Преобразует сущность в данные для чтения.</summary>
    private static TaskDetails ToDetails(TaskItem task) =>
        new(task.Id, task.Title, task.IsCompleted);

    /// <summary>Преобразует ответ репозитория в результат изменения.</summary>
    private static TaskOperationResult FromRepositoryResult(bool changed) =>
        changed ? TaskOperationResult.Success : TaskOperationResult.NotFound;
}
