using TaskList.Domain.Entities;

namespace TaskList.Application.Interfaces;

/// <summary>Определяет операции хранения задач.</summary>
public interface ITaskRepository
{
    /// <summary>Возвращает список задач.</summary>
    Task<IReadOnlyList<TaskItem>> ListAsync(int userId);

    /// <summary>Возвращает отдельный экземпляр задачи или null, если задачи нет.</summary>
    /// <remarks>Изменения экземпляра сохраняются только через методы репозитория.</remarks>
    Task<TaskItem?> GetByIdAsync(int userId, int id);

    /// <summary>Сохраняет новую задачу и возвращает назначенный хранилищем ID.</summary>
    Task<int> AddAsync(int userId, TaskItem task);

    /// <summary>Обновляет только название и возвращает false, если задачи нет.</summary>
    Task<bool> UpdateTitleAsync(int userId, int id, string title);

    /// <summary>Обновляет только статус и возвращает false, если задачи нет.</summary>
    Task<bool> UpdateCompletionAsync(int userId, int id, bool isCompleted);

    /// <summary>Возвращает true, если задача удалена.</summary>
    Task<bool> DeleteAsync(int userId, int id);
}
