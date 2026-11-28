using TaskList.Presentation.Http;

namespace TaskList.Presentation.Middleware;

/// <summary>Записывает неожиданные исключения и подготавливает ответ 500.</summary>
internal sealed class ExceptionHandlingMiddleware
{
    private readonly Func<RequestContext, Task<HttpResponse>> _next;

    /// <summary>Сохраняет обработчик, исключения которого нужно перехватить.</summary>
    public ExceptionHandlingMiddleware(Func<RequestContext, Task<HttpResponse>> next) => _next = next;

    /// <summary>Возвращает результат обработки или общее сообщение об ошибке.</summary>
    public async Task<HttpResponse> HandleAsync(RequestContext request)
    {
        try
        {
            return await _next(request);
        }
        catch (Exception exception)
        {
            await Console.Error.WriteLineAsync($"{request.Method} {request.Path}: {exception}");
            return new HttpResponse(500, "Внутренняя ошибка сервера");
        }
    }
}
