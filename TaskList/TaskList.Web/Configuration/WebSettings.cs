using System.Text.Json;

namespace TaskList.Web.Configuration;

/// <summary>Хранит адрес веб-хоста и строку подключения к PostgreSQL.</summary>
internal sealed class WebSettings
{
    public string HttpPrefix { get; init; } = "";
    public string ConnectionString { get; init; } = "";

    /// <summary>Читает и проверяет appsettings.json рядом с приложением.</summary>
    public static async Task<WebSettings> LoadAsync()
    {
        var path = Path.Combine(AppContext.BaseDirectory, "appsettings.json");
        WebSettings? settings;
        try
        {
            await using var file = File.OpenRead(path);
            settings = await JsonSerializer.DeserializeAsync<WebSettings>(file);
        }
        catch (FileNotFoundException)
        {
            throw new InvalidDataException("Файл appsettings.json отсутствует в каталоге приложения.");
        }
        catch (JsonException)
        {
            throw new InvalidDataException("Файл appsettings.json содержит некорректный JSON или неверные типы полей.");
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            throw new InvalidDataException("Не удалось прочитать файл appsettings.json.");
        }

        if (settings is null)
            throw new InvalidDataException("Файл appsettings.json должен содержать объект настроек.");

        if (string.IsNullOrWhiteSpace(settings.HttpPrefix))
            throw new InvalidDataException("Укажите HttpPrefix в appsettings.json.");

        if (string.IsNullOrWhiteSpace(settings.ConnectionString))
            throw new InvalidDataException("Укажите ConnectionString в appsettings.json.");

        return settings;
    }
}
