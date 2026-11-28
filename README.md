# TaskList — Список задач

## Запуск веб-приложения

Из корня репозитория выполни:

```sh
dotnet run --project TaskList/TaskList.Web
```

Открой `http://localhost:8080/tasks`. Веб-хост использует хранилище в памяти, поэтому после перезапуска список пуст. Для остановки нажми Ctrl+C.

Переменная `TASKLIST_HTTP_PREFIX` переопределяет адрес прослушивания. Префикс должен заканчиваться на `/`.

```sh
TASKLIST_HTTP_PREFIX=http://localhost:8081/ dotnet run --project TaskList/TaskList.Web
```

### Как проходит POST /tasks/edit

`TaskList.Web` передаёт данные запроса в конвейер логирования, обработки ошибок и маршрутизации. При регистрации контроллера маршрутизатор объединяет `[RoutePrefix("/tasks")]` и `[Route("POST", "/edit")]`. При запросе он один раз декодирует тело формы и привязывает поля `id` и `title` по `[FromForm]`. Контроллер вызывает `TaskService.RenameAsync` и при успехе возвращает `RedirectResult`. Обработчик результата подготавливает `303 See Other` с `Location: /tasks`, а хост отправляет ответ. Следующий `GET /tasks` формирует HTML из шаблона и обновлённого списка.

## Сборка слоя хранения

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
  -f TaskList/TaskList.Infrastructure/Data/Sql/schema.sql
```

Для новой базы используй `schema.sql`. Он создаёт таблицу `"TaskItem"` и допускает повторный запуск.

Для существующей базы с таблицей `tasks` один раз примени миграцию вместо `schema.sql`. Она переименует таблицу и колонки в одной транзакции, сохранив записи, первичный ключ и генерацию ID.

```sh
psql -h localhost -U tasklist_user -d tasklist_dev -v ON_ERROR_STOP=1 \
  -f TaskList/TaskList.Infrastructure/Data/Sql/rename_tasks_to_task_item.sql
```

Пример строки подключения для конструктора `PostgresTaskRepository`:

```text
Host=localhost;Port=5432;Database=tasklist_dev;Username=tasklist_user;Password=example_password
```

## Путь данных

`TaskService` применяет правила `TaskItem` и вызывает `ITaskRepository`. Репозиторий PostgreSQL передаёт мини-ORM сопоставление задачи с таблицей и колонками. При вставке мини-ORM добавляет название и статус в параметры команды Npgsql, а PostgreSQL возвращает новый ID через `RETURNING`. При чтении сопоставление извлекает значения из строки результата и передаёт их в `TaskItem.Restore`. Переименование и изменение статуса обновляют по одной колонке.
