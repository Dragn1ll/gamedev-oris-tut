using System.Security.Cryptography;
using TaskList.Application.Interfaces;
using TaskList.Domain.Entities;

namespace TaskList.Application.Services;

/// <summary>Регистрирует пользователей и проверяет их пароли.</summary>
public sealed class AuthenticationService
{
    private readonly IUserRepository _users;

    /// <summary>Задаёт хранилище пользователей.</summary>
    public AuthenticationService(IUserRepository users) => _users = users;

    /// <summary>Создаёт учётную запись с индивидуальной случайной солью.</summary>
    public async Task<bool> RegisterAsync(string login, string password)
    {
        login = login.Trim().ToLowerInvariant();
        if (!IsValidLogin(login) || password.Length is < 8 or > 128)
            return false;

        var salt = RandomNumberGenerator.GetBytes(16);
        var account = new UserAccount(0, login, salt, HashPassword(password, salt));
        return await _users.CreateAsync(account);
    }

    /// <summary>Возвращает ID пользователя, если пароль совпадает.</summary>
    public async Task<int?> AuthenticateAsync(string login, string password)
    {
        login = login.Trim().ToLowerInvariant();
        if (!IsValidLogin(login) || password.Length is < 8 or > 128)
            return null;

        var user = await _users.FindAsync(login);
        var hash = HashPassword(password, user?.Salt ?? new byte[16]);
        return user is not null && CryptographicOperations.FixedTimeEquals(hash, user.PasswordHash)
            ? user.Id
            : null;
    }

    /// <summary>Проверяет длину и допустимые символы логина.</summary>
    private static bool IsValidLogin(string login) =>
        login.Length is >= 3 and <= 40 && login.All(c => char.IsAsciiLetterOrDigit(c) || c == '_');

    /// <summary>Вычисляет хеш пароля с помощью PBKDF2-SHA256.</summary>
    private static byte[] HashPassword(string password, byte[] salt) =>
        Rfc2898DeriveBytes.Pbkdf2(password, salt, 600_000, HashAlgorithmName.SHA256, 32);
}
