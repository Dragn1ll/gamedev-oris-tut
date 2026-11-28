using Npgsql;
using TaskList.Application.Interfaces;
using TaskList.Application.Models;

namespace TaskList.Infrastructure.Data.Repositories;

/// <summary>Сохраняет учётные записи в PostgreSQL.</summary>
public sealed class UserRepository : IUserRepository, IAsyncDisposable
{
    private readonly NpgsqlDataSource _source;

    /// <summary>Создаёт источник соединений для запросов пользователей.</summary>
    public UserRepository(string connectionString) => _source = NpgsqlDataSource.Create(connectionString);

    /// <summary>Вставляет учётную запись и обрабатывает совпадение логина.</summary>
    public async Task<bool> CreateAsync(string login, byte[] salt, byte[] passwordHash)
    {
        await using var command = _source.CreateCommand("""
            INSERT INTO "UserAccount" ("Login", "Salt", "PasswordHash") VALUES ($1, $2, $3)
            ON CONFLICT ("Login") DO NOTHING
            """);
        command.Parameters.Add(new NpgsqlParameter { Value = login });
        command.Parameters.Add(new NpgsqlParameter { Value = salt });
        command.Parameters.Add(new NpgsqlParameter { Value = passwordHash });
        return await command.ExecuteNonQueryAsync() == 1;
    }

    /// <summary>Читает ID, соль и хеш по логину.</summary>
    public async Task<UserCredentials?> FindAsync(string login)
    {
        await using var command = _source.CreateCommand("""
            SELECT "Id", "Salt", "PasswordHash" FROM "UserAccount" WHERE "Login" = $1
            """);
        command.Parameters.Add(new NpgsqlParameter { Value = login });
        await using var reader = await command.ExecuteReaderAsync();
        return await reader.ReadAsync()
            ? new UserCredentials(reader.GetInt32(0), reader.GetFieldValue<byte[]>(1), reader.GetFieldValue<byte[]>(2))
            : null;
    }

    /// <summary>Освобождает источник соединений.</summary>
    public ValueTask DisposeAsync() => _source.DisposeAsync();
}
