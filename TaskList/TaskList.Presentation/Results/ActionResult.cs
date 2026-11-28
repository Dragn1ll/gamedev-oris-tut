namespace TaskList.Presentation.Results;

/// <summary>Представляет результат действия контроллера.</summary>
public abstract record ActionResult;

/// <summary>Задаёт шаблон и модель страницы.</summary>
public sealed record ViewResult(string TemplateName, object Model) : ActionResult;

/// <summary>Задаёт адрес перенаправления после изменения.</summary>
public sealed record RedirectResult(string Location) : ActionResult;

/// <summary>Задаёт статус и короткое сообщение.</summary>
public sealed record StatusResult(int StatusCode, string Message) : ActionResult;
