using System.Diagnostics;

namespace TaskList.Presentation;

/// <summary>Запускает логирование, обработку ошибок и маршрутизацию по порядку.</summary>
public sealed class RequestPipeline
{
    private readonly Func<RequestContext, Task<HttpResponse>> dispatch;

    /// <summary>Задаёт конечный обработчик запроса.</summary>
    public RequestPipeline(Func<RequestContext, Task<HttpResponse>> dispatch)
    {
        this.dispatch = dispatch;
    }

    /// <summary>Возвращает ответ после прохождения цепочки.</summary>
    public Task<HttpResponse> HandleAsync(RequestContext request) =>
        LogAsync(request, () => HandleErrorsAsync(request, () => dispatch(request)));

    /// <summary>Записывает метод, путь, статус и время обработки.</summary>
    private static async Task<HttpResponse> LogAsync(RequestContext request, Func<Task<HttpResponse>> next)
    {
        var timer = Stopwatch.StartNew();
        HttpResponse response = await next();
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
            Console.Error.WriteLine($"{request.Method} {request.Path}: {exception}");
            return new HttpResponse(500, "Внутренняя ошибка сервера");
        }
    }
}
