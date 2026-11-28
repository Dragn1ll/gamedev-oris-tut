# TaskList — Список задач

## Запуск через Docker Compose

Нужен Docker Compose 2.23.1 или новее с поддержкой `configs.content`.

Из корня репозитория выполни:

```sh
docker compose up --build -d
docker compose ps
```

Открой `http://localhost:8080/tasks`. Сервис `app` подключается к PostgreSQL по имени `db`. При первом запуске PostgreSQL создаёт таблицу из `schema.sql`, а Compose ждёт готовности базы перед запуском приложения.

Для остановки выполни `docker compose down`. Именованный том сохраняет задачи при остановке и повторном запуске.

Все настройки Compose заданы в `compose.yaml`. Сервис `app` получает встроенный JSON как `/app/appsettings.json`, слушает `http://+:8080/` и подключается к `db:5432`. Имя базы, пользователь и учебный пароль совпадают со значениями в `db.environment`. При изменении реквизитов обнови оба блока.

### Вход и сессия

Открой `/register`, создай учётную запись, затем войди на `/login`. Вход выдаёт cookie `sessionToken` на восемь часов. Сессии хранятся в памяти хоста, поэтому после его перезапуска нужно войти снова. Кнопка «Выйти» отзывает текущую сессию. После входа в списке доступны только задачи текущего пользователя.

### Обновление существующей базы Compose

PostgreSQL запускает скрипты из `/docker-entrypoint-initdb.d/` только при инициализации пустого тома. Если том уже содержит старую таблицу `tasks`, запусти базу и один раз примени миграцию вручную:

```sh
docker compose up -d db
docker compose exec -T db sh -c 'exec psql -U "$POSTGRES_USER" -d "$POSTGRES_DB" -v ON_ERROR_STOP=1' \
  < TaskList/TaskList.Infrastructure/Data/Sql/rename_tasks_to_task_item.sql
```

Если база уже содержит таблицу `"TaskItem"`, миграция имён не нужна. Для инициализированной базы без таблиц можно той же командой `psql` применить `schema.sql`.

Если таблица `"TaskItem"` уже создана по старой схеме, добавь учётные записи и владельцев перед запуском новой версии:

```sh
docker compose up -d db
docker compose exec -T db sh -c 'exec psql -U "$POSTGRES_USER" -d "$POSTGRES_DB" -v ON_ERROR_STOP=1' \
  < TaskList/TaskList.Infrastructure/Data/Sql/add_authentication.sql
docker compose up --build -d
```

Миграция сохраняет старые задачи без владельца. Такие задачи скрыты от всех пользователей до явного назначения владельца. Зарегистрируй нужного пользователя, затем в `psql` укажи его логин и проверенные идентификаторы задач. Пример для одной задачи:

```sql
UPDATE "TaskItem" AS task
SET "OwnerId" = account."Id"
FROM "UserAccount" AS account
WHERE account."Login" = 'example_user' AND task."Id" = 42 AND task."OwnerId" IS NULL;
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

Для уже существующей таблицы `"TaskItem"` примени `add_authentication.sql` командой `psql` выше, заменив путь к скрипту. Для новой базы достаточно `schema.sql`.

Для запуска вне Docker настрой `HttpPrefix` и `ConnectionString` в `TaskList/TaskList.Web/appsettings.json`. По умолчанию хост слушает `http://localhost:8080/` и подключается к локальной PostgreSQL на порту `5432` с учебными реквизитами. При сборке и публикации файл копируется рядом с приложением, откуда хост его и читает.

```sh
dotnet run --project TaskList/TaskList.Web
```

Для остановки нажми Ctrl+C.

## Путь данных

`TaskService` применяет правила `TaskItem` и вызывает `ITaskRepository`. Реализация `TaskItemRepository` обращается к набору задач в `TaskListDbContext`. При вставке мини-ORM добавляет название и статус в параметры команды Npgsql, а PostgreSQL возвращает новый ID через `RETURNING`. При чтении сопоставление извлекает значения из строки результата и передаёт их в `TaskItem.Restore`. Переименование и изменение статуса обновляют по одной колонке.
