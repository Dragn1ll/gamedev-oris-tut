CREATE TABLE IF NOT EXISTS "TaskItem" (
    "Id" integer GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    "Title" text NOT NULL,
    "IsCompleted" boolean NOT NULL DEFAULT false
);
