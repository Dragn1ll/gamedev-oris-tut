namespace TaskList.Domain;

/// <summary>Представляет задачу в списке.</summary>
public class TaskItem
{
    public int Id { get; }
    public string Title { get; private set; }
    public bool IsCompleted { get; private set; }

    /// <summary>Создаёт невыполненную задачу с проверенным названием.</summary>
    public TaskItem(string title)
    {
        Title = NormalizeTitle(title);
    }

    /// <summary>Меняет название задачи после проверки.</summary>
    public void Rename(string title)
    {
        Title = NormalizeTitle(title);
    }

    /// <summary>Отмечает задачу выполненной.</summary>
    public void Complete()
    {
        IsCompleted = true;
    }

    /// <summary>Проверяет название и удаляет пробелы по краям.</summary>
    private static string NormalizeTitle(string title)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Название задачи должно содержать хотя бы один непробельный символ.", nameof(title));

        return title.Trim();
    }
}
