using System.ComponentModel.DataAnnotations;

namespace TaskList.Domain.Entities;

/// <summary>Представляет учётную запись пользователя.</summary>
public sealed class UserAccount
{
    [Key]
    public int Id { get; }
    public string Login { get; }
    public byte[] Salt { get; }
    public byte[] PasswordHash { get; }

    /// <summary>Создаёт учётную запись с логином, солью и хешем пароля.</summary>
    public UserAccount(int id, string login, byte[] salt, byte[] passwordHash)
    {
        Id = id;
        Login = login;
        Salt = salt;
        PasswordHash = passwordHash;
    }
}
