using TaskList.Application.Results;
using TaskList.Application.Services;
using TaskList.Presentation.Binding;
using TaskList.Presentation.Http;
using TaskList.Presentation.Middleware;
using TaskList.Presentation.Results;
using TaskList.Presentation.Routing;
using TaskList.Presentation.ViewModels;

namespace TaskList.Presentation.Controllers;

/// <summary>Обрабатывает просмотр и изменение задач через HTML-формы.</summary>
[Authorize]
[RoutePrefix("/tasks")]
public sealed class TasksController
{
    private readonly TaskService _tasks;

    /// <summary>Задаёт сценарии работы с задачами.</summary>
    public TasksController(TaskService tasks) => _tasks = tasks;

    /// <summary>Готовит страницу списка задач.</summary>
    [Route("GET", "/")]
    public async Task<ActionResult> Index(RequestContext request) =>
        new ViewResult("tasks.html", new TasksPage("Мои задачи", await _tasks.ListAsync(request.UserId!.Value)));

    /// <summary>Готовит форму редактирования существующей задачи.</summary>
    [Route("GET", "/edit")]
    public async Task<ActionResult> Edit(RequestContext request, [FromQuery] int id)
    {
        if (id <= 0)
            return InvalidId();

        var task = await _tasks.GetByIdAsync(request.UserId!.Value, id);
        return task is null ? MissingTask() : new ViewResult("task-edit.html", task);
    }

    /// <summary>Создаёт задачу по названию из формы.</summary>
    [Route("POST", "/create")]
    public async Task<ActionResult> Create(RequestContext request, [FromForm] string title) =>
        ToActionResult((await _tasks.CreateAsync(request.UserId!.Value, title)).Status);

    /// <summary>Переименовывает задачу по данным формы.</summary>
    [Route("POST", "/edit")]
    public async Task<ActionResult> Rename(RequestContext request, [FromForm] int id, [FromForm] string title) =>
        id <= 0 ? InvalidId() : ToActionResult(await _tasks.RenameAsync(request.UserId!.Value, id, title));

    /// <summary>Отмечает задачу выполненной.</summary>
    [Route("POST", "/complete")]
    public async Task<ActionResult> Complete(RequestContext request, [FromForm] int id) =>
        id <= 0 ? InvalidId() : ToActionResult(await _tasks.CompleteAsync(request.UserId!.Value, id));

    /// <summary>Удаляет задачу по ID из формы.</summary>
    [Route("POST", "/delete")]
    public async Task<ActionResult> Delete(RequestContext request, [FromForm] int id) =>
        id <= 0 ? InvalidId() : ToActionResult(await _tasks.DeleteAsync(request.UserId!.Value, id));

    /// <summary>Преобразует результат сценария в результат HTTP-действия.</summary>
    private static ActionResult ToActionResult(TaskOperationResult result) => result switch
    {
        TaskOperationResult.Success => new RedirectResult("/tasks"),
        TaskOperationResult.NotFound => MissingTask(),
        TaskOperationResult.InvalidTitle => new StatusResult(400, "Введите название задачи"),
        _ => throw new InvalidOperationException($"Неизвестный результат сценария: {result}.")
    };

    /// <summary>Возвращает сообщение о некорректном ID.</summary>
    private static StatusResult InvalidId() => new(400, "ID задачи должен быть положительным");

    /// <summary>Возвращает сообщение об отсутствующей задаче.</summary>
    private static StatusResult MissingTask() => new(404, "Задача не найдена");
}
