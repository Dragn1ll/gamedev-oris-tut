using TaskList.Domain.Entities;

namespace TaskList.Application.Interfaces;

/// <summary>Хранит учётные записи пользователей.</summary>
public interface IUserRepository
{
    /// <summary>Создаёт пользователя и возвращает признак успеха.</summary>
    Task<bool> CreateAsync(UserAccount account);

    /// <summary>Возвращает учётную запись по логину.</summary>
    Task<UserAccount?> FindAsync(string login);
}
