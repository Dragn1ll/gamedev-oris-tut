namespace TaskList.Presentation.Templating;

/// <summary>Загружает HTML-шаблоны из каталога приложения.</summary>
internal static class TemplateLoader
{
    /// <summary>Читает шаблон по имени файла в папке Views.</summary>
    public static Task<string> LoadAsync(string templateName)
    {
        var path = Path.Combine(AppContext.BaseDirectory, "Views", templateName);
        return File.ReadAllTextAsync(path);
    }
}
