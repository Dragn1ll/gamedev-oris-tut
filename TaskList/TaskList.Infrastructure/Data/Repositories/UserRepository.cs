using Npgsql;
using TaskList.Application.Interfaces;
using TaskList.Domain.Entities;

namespace TaskList.Infrastructure.Data.Repositories;

/// <summary>Сохраняет учётные записи в PostgreSQL.</summary>
public sealed class UserRepository : IUserRepository, IAsyncDisposable
{
    private readonly NpgsqlDataSource _source;

    /// <summary>Создаёт источник соединений для запросов пользователей.</summary>
    public UserRepository(string connectionString) => _source = NpgsqlDataSource.Create(connectionString);

    /// <summary>Вставляет учётную запись и обрабатывает совпадение логина.</summary>
    public async Task<bool> CreateAsync(UserAccount account)
    {
        await using var command = _source.CreateCommand("""
            INSERT INTO "UserAccount" ("Login", "Salt", "PasswordHash") VALUES ($1, $2, $3)
            ON CONFLICT ("Login") DO NOTHING
            """);
        command.Parameters.Add(new NpgsqlParameter { Value = account.Login });
        command.Parameters.Add(new NpgsqlParameter { Value = account.Salt });
        command.Parameters.Add(new NpgsqlParameter { Value = account.PasswordHash });
        return await command.ExecuteNonQueryAsync() == 1;
    }

    /// <summary>Восстанавливает учётную запись по логину.</summary>
    public async Task<UserAccount?> FindAsync(string login)
    {
        await using var command = _source.CreateCommand("""
            SELECT "Id", "Login", "Salt", "PasswordHash" FROM "UserAccount" WHERE "Login" = $1
            """);
        command.Parameters.Add(new NpgsqlParameter { Value = login });
        await using var reader = await command.ExecuteReaderAsync();
        return await reader.ReadAsync()
            ? new UserAccount(reader.GetInt32(0), reader.GetString(1),
                reader.GetFieldValue<byte[]>(2), reader.GetFieldValue<byte[]>(3))
            : null;
    }

    /// <summary>Освобождает источник соединений.</summary>
    public ValueTask DisposeAsync() => _source.DisposeAsync();
}
