# TaskList — Список задач

Для сборки слоя хранения нужен .NET SDK 10. Из корня репозитория выполни:

```sh
dotnet build TaskList/TaskList.Infrastructure/TaskList.Infrastructure.csproj
```

## Подготовка PostgreSQL

На локальном сервере создай учебную роль и базу. В примере `postgres` — роль администратора.

```sh
createuser -U postgres -P tasklist_user
createdb -U postgres -O tasklist_user tasklist_dev
psql -h localhost -U tasklist_user -d tasklist_dev -v ON_ERROR_STOP=1 \
  -f TaskList/TaskList.Infrastructure/Sql/schema.sql
```

Схему можно применить повторно. Она сохраняет существующие задачи. Пример строки подключения для конструктора `PostgresTaskRepository`:

```text
Host=localhost;Port=5432;Database=tasklist_dev;Username=tasklist_user;Password=example_password
```

## Путь данных

`TaskService` применяет правила `TaskItem` и вызывает `ITaskRepository`. Репозиторий PostgreSQL передаёт мини-ORM сопоставление задачи с таблицей и колонками. При вставке мини-ORM добавляет название и статус в параметры команды Npgsql, а PostgreSQL возвращает новый ID через `RETURNING`. При чтении сопоставление извлекает значения из строки результата и передаёт их в `TaskItem.Restore`. Переименование и изменение статуса обновляют по одной колонке.
