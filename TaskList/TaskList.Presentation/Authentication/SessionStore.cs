using System.Security.Cryptography;

namespace TaskList.Presentation.Authentication;

/// <summary>Хранит отзывные сессии пользователей в памяти процесса.</summary>
public sealed class SessionStore
{
    public const int LifetimeSeconds = 8 * 60 * 60;
    private readonly Dictionary<string, (int UserId, DateTimeOffset Expires)> _sessions = new();
    private readonly object _gate = new();
    private readonly TimeProvider _clock;

    /// <summary>Задаёт часы для проверки срока действия сессий.</summary>
    public SessionStore(TimeProvider clock) => _clock = clock;

    /// <summary>Выдаёт случайный токен и удаляет накопившиеся просроченные сессии.</summary>
    public string Create(int userId)
    {
        lock (_gate)
        {
            var now = _clock.GetUtcNow();
            foreach (var expired in _sessions.Where(entry => entry.Value.Expires <= now).Select(entry => entry.Key).ToArray())
                _sessions.Remove(expired);

            var token = Convert.ToHexString(RandomNumberGenerator.GetBytes(32));
            _sessions.Add(token, (userId, now.AddSeconds(LifetimeSeconds)));
            return token;
        }
    }

    /// <summary>Возвращает ID владельца действующей сессии.</summary>
    public int? FindUser(string? token)
    {
        lock (_gate)
            return token is not null && _sessions.TryGetValue(token, out var session) &&
                session.Expires > _clock.GetUtcNow() ? session.UserId : null;
    }

    /// <summary>Отзывает указанную сессию.</summary>
    public void Revoke(string? token)
    {
        lock (_gate)
        {
            if (token is not null)
                _sessions.Remove(token);
        }
    }
}
