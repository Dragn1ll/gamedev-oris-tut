using TaskList.Application.Services;
using TaskList.Presentation.Authentication;
using TaskList.Presentation.Binding;
using TaskList.Presentation.Http;
using TaskList.Presentation.Middleware;
using TaskList.Presentation.Results;
using TaskList.Presentation.Routing;
using TaskList.Presentation.ViewModels;

namespace TaskList.Presentation.Controllers;

/// <summary>Обрабатывает регистрацию, вход и выход.</summary>
public sealed class AuthController
{
    private readonly AuthenticationService _authentication;
    private readonly SessionStore _sessions;

    /// <summary>Задаёт сервис учётных записей и хранилище сессий.</summary>
    public AuthController(AuthenticationService authentication, SessionStore sessions)
    {
        _authentication = authentication;
        _sessions = sessions;
    }

    /// <summary>Показывает форму входа.</summary>
    [Route("GET", "/login")]
    public Task<ActionResult> LoginForm() =>
        Task.FromResult<ActionResult>(new ViewResult("login.html", new AuthPage()));

    /// <summary>Показывает форму регистрации.</summary>
    [Route("GET", "/register")]
    public Task<ActionResult> RegisterForm() =>
        Task.FromResult<ActionResult>(new ViewResult("register.html", new AuthPage()));

    /// <summary>Создаёт учётную запись и направляет пользователя на вход.</summary>
    [Route("POST", "/register")]
    public async Task<ActionResult> Register([FromForm] string login, [FromForm] string password) =>
        await _authentication.RegisterAsync(login, password)
            ? new RedirectResult("/login")
            : new ViewResult("register.html", new AuthPage("Проверьте данные или выберите другой логин."))
                { StatusCode = 400 };

    /// <summary>Проверяет пароль и выдаёт новую сессию.</summary>
    [Route("POST", "/login")]
    public async Task<ActionResult> Login(RequestContext request, [FromForm] string login, [FromForm] string password)
    {
        var userId = await _authentication.AuthenticateAsync(login, password);
        if (userId is null)
            return new ViewResult("login.html", new AuthPage("Неверный логин или пароль.")) { StatusCode = 401 };

        _sessions.Revoke(SessionCookie.Read(request));
        var token = _sessions.Create(userId.Value);
        return new RedirectResult("/tasks")
            { SetCookie = SessionCookie.Format(token, request.IsSecureConnection, SessionStore.LifetimeSeconds) };
    }

    /// <summary>Отзывает сессию и удаляет cookie.</summary>
    [Authorize]
    [Route("POST", "/logout")]
    public Task<ActionResult> Logout(RequestContext request)
    {
        _sessions.Revoke(SessionCookie.Read(request));
        return Task.FromResult<ActionResult>(new RedirectResult("/login")
            { SetCookie = SessionCookie.Format("", request.IsSecureConnection, 0) });
    }
}
