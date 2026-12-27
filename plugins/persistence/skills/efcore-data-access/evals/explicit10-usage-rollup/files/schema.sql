CREATE TABLE "UsageEvents" (
  "Id" bigint PRIMARY KEY,
  "AccountId" bigint NOT NULL,
  "OccurredUtc" timestamptz NOT NULL,
  "ApiKey" text COLLATE "C" NOT NULL CHECK ("ApiKey" ~ '^[0-9a-z]+$'),
  "Units" bigint NOT NULL CHECK ("Units" >= 0)
);
CREATE INDEX "IX_UsageEvents_AccountId_OccurredUtc"
  ON "UsageEvents"("AccountId", "OccurredUtc");
