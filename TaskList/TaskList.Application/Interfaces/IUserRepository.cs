using TaskList.Application.Models;

namespace TaskList.Application.Interfaces;

/// <summary>Хранит учётные записи пользователей.</summary>
public interface IUserRepository
{
    /// <summary>Создаёт пользователя и возвращает признак успеха.</summary>
    Task<bool> CreateAsync(string login, byte[] salt, byte[] passwordHash);

    /// <summary>Возвращает данные для проверки пароля по логину.</summary>
    Task<UserCredentials?> FindAsync(string login);
}
