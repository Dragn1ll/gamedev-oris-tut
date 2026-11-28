using TaskList.Presentation.Authentication;
using TaskList.Presentation.Http;
using TaskList.Presentation.Routing;

namespace TaskList.Presentation.Middleware;

/// <summary>Проверяет сессию перед выполнением действия контроллера.</summary>
public sealed class AuthorizationMiddleware
{
    private readonly SessionStore _sessions;
    private readonly Router _router;

    /// <summary>Задаёт хранилище сессий и маршрутизатор.</summary>
    public AuthorizationMiddleware(SessionStore sessions, Router router)
    {
        _sessions = sessions;
        _router = router;
    }

    /// <summary>Передаёт запрос с ID пользователя или перенаправляет на вход.</summary>
    public async Task<HttpResponse> HandleAsync(RequestContext request)
    {
        var userId = _sessions.FindUser(SessionCookie.Read(request));
        var protectedRoute = _router.RequiresAuthorization(request);
        if (userId is null && protectedRoute is true)
            return new HttpResponse(303,
                new Dictionary<string, string> { ["Location"] = "/login", ["Cache-Control"] = "no-store" }, "");

        if (protectedRoute is not null && request.Method == "POST" && request.Headers["Origin"] is { } origin &&
            !string.Equals(origin, request.ServerOrigin, StringComparison.OrdinalIgnoreCase))
            return new HttpResponse(403, "Запрос с другого сайта отклонён");

        var response = await _router.DispatchAsync(request with { UserId = userId });
        if (protectedRoute is not true && !response.Headers.ContainsKey("Set-Cookie"))
            return response;

        var headers = new Dictionary<string, string>(response.Headers) { ["Cache-Control"] = "no-store" };
        return response with { Headers = headers };
    }
}
