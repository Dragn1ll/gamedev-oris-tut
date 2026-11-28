using System.ComponentModel.DataAnnotations;

namespace TaskList.Domain.Entities;

/// <summary>Представляет задачу в списке.</summary>
public class TaskItem
{
    [Key]
    public int Id { get; }
    public string Title { get; private set; }
    public bool IsCompleted { get; private set; }

    /// <summary>Создаёт невыполненную задачу с проверенным названием.</summary>
    public TaskItem(string title)
    {
        Title = NormalizeTitle(title);
    }

    /// <summary>Восстанавливает состояние сохранённой задачи.</summary>
    private TaskItem(int id, string title, bool isCompleted) : this(title)
    {
        Id = id;
        IsCompleted = isCompleted;
    }

    /// <summary>Создаёт экземпляр сохранённой задачи с положительным ID.</summary>
    public static TaskItem Restore(int id, string title, bool isCompleted)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(id);
        return new TaskItem(id, title, isCompleted);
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
