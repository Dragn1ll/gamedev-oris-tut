BEGIN;

CREATE TABLE IF NOT EXISTS "UserAccount" (
    "Id" integer GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    "Login" text NOT NULL UNIQUE,
    "Salt" bytea NOT NULL,
    "PasswordHash" bytea NOT NULL
);

ALTER TABLE "TaskItem" ADD COLUMN IF NOT EXISTS "OwnerId" integer REFERENCES "UserAccount" ("Id");
CREATE INDEX IF NOT EXISTS "TaskItem_OwnerId_Id_idx" ON "TaskItem" ("OwnerId", "Id");

COMMIT;
