using System.Diagnostics;
using TaskList.Presentation.Http;

namespace TaskList.Presentation.Middleware;

/// <summary>Запускает логирование, обработку ошибок и маршрутизацию по порядку.</summary>
public sealed class RequestPipeline
{
    private readonly Func<RequestContext, Task<HttpResponse>> _dispatch;

    /// <summary>Задаёт конечный обработчик запроса.</summary>
    public RequestPipeline(Func<RequestContext, Task<HttpResponse>> dispatch)
    {
        _dispatch = dispatch;
    }

    /// <summary>Возвращает ответ после прохождения цепочки.</summary>
    public Task<HttpResponse> HandleAsync(RequestContext request) =>
        LogAsync(request, () => HandleErrorsAsync(request, () => _dispatch(request)));

    /// <summary>Записывает метод, путь, статус и время обработки.</summary>
    private static async Task<HttpResponse> LogAsync(RequestContext request, Func<Task<HttpResponse>> next)
    {
        var timer = Stopwatch.StartNew();
        var response = await next();
        Console.WriteLine($"{request.Method} {request.Path} → {response.StatusCode} ({timer.ElapsedMilliseconds} мс)");
        return response;
    }

    /// <summary>Записывает исключение и возвращает клиенту ответ 500.</summary>
    private static async Task<HttpResponse> HandleErrorsAsync(RequestContext request, Func<Task<HttpResponse>> next)
    {
        try
        {
            return await next();
        }
        catch (Exception exception)
        {
            await Console.Error.WriteLineAsync($"{request.Method} {request.Path}: {exception}");
            return new HttpResponse(500, "Внутренняя ошибка сервера");
        }
    }
}
