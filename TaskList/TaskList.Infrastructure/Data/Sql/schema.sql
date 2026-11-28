CREATE TABLE IF NOT EXISTS "UserAccount" (
    "Id" integer GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    "Login" text NOT NULL UNIQUE,
    "Salt" bytea NOT NULL,
    "PasswordHash" bytea NOT NULL
);

CREATE TABLE IF NOT EXISTS "TaskItem" (
    "Id" integer GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    "Title" text NOT NULL,
    "IsCompleted" boolean NOT NULL DEFAULT false,
    "OwnerId" integer NOT NULL REFERENCES "UserAccount" ("Id")
);

CREATE INDEX IF NOT EXISTS "TaskItem_OwnerId_Id_idx" ON "TaskItem" ("OwnerId", "Id");
