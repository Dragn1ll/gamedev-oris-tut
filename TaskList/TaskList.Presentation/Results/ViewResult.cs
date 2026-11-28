namespace TaskList.Presentation.Results;

/// <summary>Задаёт шаблон и модель страницы.</summary>
public sealed record ViewResult(string TemplateName, object Model) : ActionResult;
