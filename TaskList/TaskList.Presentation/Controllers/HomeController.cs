using TaskList.Presentation.Results;
using TaskList.Presentation.Routing;

namespace TaskList.Presentation.Controllers;

/// <summary>Обрабатывает запрос к главной странице.</summary>
public sealed class HomeController
{
    /// <summary>Возвращает сообщение о работе сервера.</summary>
    [Route("GET", "/")]
    public Task<ActionResult> IndexAsync() =>
        Task.FromResult<ActionResult>(new StatusResult(200, "Сервер работает"));
}
