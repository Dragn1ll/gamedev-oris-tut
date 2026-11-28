namespace TaskList.Application.Models;

/// <summary>Содержит данные для проверки пароля пользователя.</summary>
public sealed record UserCredentials(int Id, byte[] Salt, byte[] PasswordHash);
