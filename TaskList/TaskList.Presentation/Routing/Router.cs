using System.Globalization;
using System.Net;
using System.Net.Http.Headers;
using System.Reflection;
using TaskList.Presentation.Binding;
using TaskList.Presentation.Http;
using TaskList.Presentation.Middleware;
using TaskList.Presentation.Results;

namespace TaskList.Presentation.Routing;

/// <summary>Находит действия контроллеров по HTTP-методу и пути.</summary>
public sealed class Router
{
    private readonly Dictionary<(string Method, string Path), (Func<RequestContext, Task<ActionResult>> Handler, bool RequiresAuthorization)> _routes = new();
    private readonly ActionResultExecutor _executor;

    /// <summary>Задаёт обработчик результатов действий.</summary>
    public Router(ActionResultExecutor executor)
    {
        _executor = executor;
    }

    /// <summary>Регистрирует публичные методы контроллера с атрибутом маршрута.</summary>
    public void Register(object controller)
    {
        var type = controller.GetType();
        var prefix = type.GetCustomAttribute<RoutePrefixAttribute>()?.Path.Trim('/') ?? "";
        var pending = new Dictionary<(string Method, string Path), (Func<RequestContext, Task<ActionResult>> Handler, bool RequiresAuthorization)>();
        var authorizeController = type.IsDefined(typeof(AuthorizeAttribute), inherit: true);
        foreach (var action in type.GetMethods(BindingFlags.Public | BindingFlags.Instance))
        {
            foreach (var route in action.GetCustomAttributes<RouteAttribute>())
            {
                var path = "/" + string.Join("/", new[] { prefix, route.Path.Trim('/') }.Where(part => part.Length > 0));
                var key = (route.Method.ToUpperInvariant(), path);
                if (_routes.ContainsKey(key) || !pending.TryAdd(key, (BindAction(controller, action),
                    authorizeController || action.IsDefined(typeof(AuthorizeAttribute), inherit: true))))
                    throw new InvalidOperationException($"Маршрут {key.Item1} {path} уже зарегистрирован.");
            }
        }

        foreach (var entry in pending)
            _routes.Add(entry.Key, entry.Value);
    }

    /// <summary>Возвращает признак защиты или null для неизвестного маршрута.</summary>
    internal bool? RequiresAuthorization(RequestContext request) =>
        _routes.TryGetValue((request.Method.ToUpperInvariant(), request.Path), out var route)
            ? route.RequiresAuthorization
            : null;

    /// <summary>Выполняет действие маршрута и преобразует его результат в ответ.</summary>
    public async Task<HttpResponse> DispatchAsync(RequestContext request)
    {
        var result = _routes.TryGetValue((request.Method.ToUpperInvariant(), request.Path), out var handler)
            ? await handler.Handler(request)
            : new StatusResult(404, "Страница не найдена");
        return await _executor.ExecuteAsync(result);
    }

    /// <summary>Проверяет параметры действия и создаёт обработчик их привязки.</summary>
    private static Func<RequestContext, Task<ActionResult>> BindAction(object controller, MethodInfo action)
    {
        var parameters = action.GetParameters();
        var fromForm = parameters.Select(parameter => parameter.IsDefined(typeof(FromFormAttribute))).ToArray();
        for (var i = 0; i < parameters.Length; i++)
        {
            var parameter = parameters[i];
            if (parameter.ParameterType == typeof(RequestContext) &&
                !fromForm[i] && !parameter.IsDefined(typeof(FromQueryAttribute)))
                continue;

            if (fromForm[i] == parameter.IsDefined(typeof(FromQueryAttribute)) ||
                (parameter.ParameterType != typeof(int) && parameter.ParameterType != typeof(string)))
                throw new InvalidOperationException($"Неподдерживаемый параметр {action.Name}.{parameter.Name}.");
        }

        if (action.ReturnType != typeof(Task<ActionResult>))
            throw new InvalidOperationException($"Действие {action.Name} должно возвращать Task<ActionResult>.");

        var needsForm = fromForm.Contains(true);
        return async request =>
        {
            Dictionary<string, string>? form = null;
            if (needsForm)
            {
                if (!MediaTypeHeaderValue.TryParse(request.Headers["Content-Type"], out var contentType) ||
                    !string.Equals(contentType.MediaType, "application/x-www-form-urlencoded", StringComparison.OrdinalIgnoreCase))
                    return new StatusResult(415, "Ожидались данные HTML-формы");

                form = await ReadFormAsync(request.Body);
            }

            var arguments = new object[parameters.Length];
            for (var i = 0; i < parameters.Length; i++)
            {
                if (parameters[i].ParameterType == typeof(RequestContext))
                {
                    arguments[i] = request;
                    continue;
                }

                var name = parameters[i].Name!;
                var value = fromForm[i] ? form!.GetValueOrDefault(name) : request.Query[name];
                if (value is null)
                    return new StatusResult(400, $"Отсутствует параметр «{name}»");

                if (parameters[i].ParameterType == typeof(int))
                {
                    if (!int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var number))
                        return new StatusResult(400, $"Параметр «{name}» должен быть целым числом");

                    arguments[i] = number;
                }
                else
                {
                    arguments[i] = value;
                }
            }

            var result = (Task<ActionResult>)action.Invoke(controller, BindingFlags.DoNotWrapExceptions, null, arguments, null)!;
            return await result;
        };
    }

    /// <summary>Читает тело формы и декодирует имена и значения её полей.</summary>
    private static async Task<Dictionary<string, string>> ReadFormAsync(Stream body)
    {
        using var reader = new StreamReader(body, leaveOpen: true);
        var fields = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        foreach (var field in (await reader.ReadToEndAsync()).Split('&', StringSplitOptions.RemoveEmptyEntries))
        {
            var pair = field.Split('=', 2);
            fields[WebUtility.UrlDecode(pair[0])] = pair.Length == 2 ? WebUtility.UrlDecode(pair[1]) : "";
        }

        return fields;
    }
}
