namespace TaskList.Presentation.Results;

/// <summary>Задаёт адрес перенаправления после изменения.</summary>
public sealed record RedirectResult(string Location) : ActionResult
{
    public string? SetCookie { get; init; }
}
