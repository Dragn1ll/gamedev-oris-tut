BEGIN;

ALTER TABLE tasks RENAME TO "TaskItem";
ALTER TABLE "TaskItem" RENAME COLUMN id TO "Id";
ALTER TABLE "TaskItem" RENAME COLUMN title TO "Title";
ALTER TABLE "TaskItem" RENAME COLUMN is_completed TO "IsCompleted";

COMMIT;
