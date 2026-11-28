using TaskList.Presentation.Http;
using TaskList.Presentation.Templating;

namespace TaskList.Presentation.Results;

/// <summary>Преобразует результат контроллера в подготовленный HTTP-ответ.</summary>
public sealed class ActionResultExecutor
{
    /// <summary>Готовит ответ с HTML, перенаправлением или текстовым сообщением.</summary>
    public async Task<HttpResponse> ExecuteAsync(ActionResult result) => result switch
    {
        ViewResult view => await RenderViewAsync(view),
        RedirectResult redirect => new HttpResponse(303,
            new Dictionary<string, string> { ["Location"] = redirect.Location }, ""),
        StatusResult status => new HttpResponse(status.StatusCode, status.Message),
        _ => throw new InvalidOperationException($"Неизвестный результат действия: {result.GetType().Name}.")
    };

    /// <summary>Загружает шаблон из выходной папки приложения и формирует HTML.</summary>
    private static async Task<HttpResponse> RenderViewAsync(ViewResult view)
    {
        var path = Path.Combine(AppContext.BaseDirectory, "Views", view.TemplateName);
        var template = await File.ReadAllTextAsync(path);
        return new HttpResponse(200, new Dictionary<string, string> { ["Content-Type"] = "text/html; charset=utf-8" },
            HtmlTemplate.Render(template, view.Model));
    }
}
