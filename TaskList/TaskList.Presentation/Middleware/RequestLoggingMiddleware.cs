using System.Diagnostics;
using TaskList.Presentation.Http;

namespace TaskList.Presentation.Middleware;

/// <summary>Записывает начало запроса и итог обработки.</summary>
internal sealed class RequestLoggingMiddleware
{
    private readonly Func<RequestContext, Task<HttpResponse>> _next;

    /// <summary>Сохраняет следующий обработчик запроса.</summary>
    public RequestLoggingMiddleware(Func<RequestContext, Task<HttpResponse>> next) => _next = next;

    /// <summary>Записывает метод и путь, а затем статус и длительность обработки.</summary>
    public async Task<HttpResponse> HandleAsync(RequestContext request)
    {
        var timer = Stopwatch.StartNew();
        Console.WriteLine($"→ {request.Method} {request.Path}");
        var response = await _next(request);
        Console.WriteLine($"← {request.Method} {request.Path} {response.StatusCode} ({timer.ElapsedMilliseconds} мс)");
        return response;
    }
}
