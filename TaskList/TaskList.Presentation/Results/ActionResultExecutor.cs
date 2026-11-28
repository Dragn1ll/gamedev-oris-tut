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
        RedirectResult redirect => Redirect(redirect),
        StatusResult status => new HttpResponse(status.StatusCode, status.Message),
        _ => throw new InvalidOperationException($"Неизвестный результат действия: {result.GetType().Name}.")
    };

    /// <summary>Готовит перенаправление и при необходимости передаёт cookie.</summary>
    private static HttpResponse Redirect(RedirectResult result)
    {
        var headers = new Dictionary<string, string> { ["Location"] = result.Location };
        if (result.SetCookie is { } cookie)
            headers["Set-Cookie"] = cookie;

        return new HttpResponse(303, headers, "");
    }

    /// <summary>Загружает шаблон из выходной папки приложения и формирует HTML.</summary>
    private static async Task<HttpResponse> RenderViewAsync(ViewResult view)
    {
        var template = await TemplateLoader.LoadAsync(view.TemplateName);
        return new HttpResponse(view.StatusCode, new Dictionary<string, string> { ["Content-Type"] = "text/html; charset=utf-8" },
            HtmlTemplate.Render(template, view.Model));
    }
}
