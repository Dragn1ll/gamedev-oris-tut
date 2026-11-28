using TaskList.Presentation.Http;

namespace TaskList.Presentation.Authentication;

/// <summary>Читает и формирует cookie серверной сессии.</summary>
internal static class SessionCookie
{
    private const string Name = "sessionToken";

    /// <summary>Читает токен из заголовков Cookie.</summary>
    public static string? Read(RequestContext request)
    {
        foreach (var header in request.Headers.GetValues("Cookie") ?? [])
        {
            foreach (var cookie in header.Split(';', StringSplitOptions.TrimEntries))
            {
                if (cookie.StartsWith(Name + "=", StringComparison.Ordinal))
                    return cookie[(Name.Length + 1)..];
            }
        }

        return null;
    }

    /// <summary>Формирует заголовок для установки или удаления cookie.</summary>
    public static string Format(string token, bool secure, int maxAge) =>
        $"{Name}={token}; Path=/; Max-Age={maxAge}; HttpOnly; SameSite=Lax" + (secure ? "; Secure" : "");
}
