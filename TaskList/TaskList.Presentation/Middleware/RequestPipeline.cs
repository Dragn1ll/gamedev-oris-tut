using TaskList.Presentation.Http;

namespace TaskList.Presentation.Middleware;

/// <summary>Запускает логирование, обработку ошибок и маршрутизацию по порядку.</summary>
public sealed class RequestPipeline
{
    private readonly RequestLoggingMiddleware _logging;

    /// <summary>Собирает цепочку вокруг конечного обработчика запроса.</summary>
    public RequestPipeline(Func<RequestContext, Task<HttpResponse>> dispatch)
    {
        var errors = new ExceptionHandlingMiddleware(dispatch);
        _logging = new RequestLoggingMiddleware(errors.HandleAsync);
    }

    /// <summary>Возвращает ответ после прохождения цепочки.</summary>
    public Task<HttpResponse> HandleAsync(RequestContext request) => _logging.HandleAsync(request);
}
