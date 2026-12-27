CREATE TABLE "MeterEvents" (
    "EventId" uuid PRIMARY KEY,
    "NetworkId" integer NOT NULL,
    "OccurredAt" timestamp with time zone NOT NULL,
    "Reading" numeric NOT NULL
);
CREATE INDEX "IX_MeterEvents_NetworkId_OccurredAt_EventId"
ON "MeterEvents" ("NetworkId", "OccurredAt", "EventId");
