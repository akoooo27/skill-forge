CREATE TABLE "Units" ("Id" bigint PRIMARY KEY, "HoldId" uuid NULL);
CREATE TABLE "Releases" ("HoldId" uuid PRIMARY KEY, "UnitId" bigint NOT NULL);
