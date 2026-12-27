CREATE TABLE "Shifts" (
    "DistrictId" integer NOT NULL,
    "ShiftId" bigint NOT NULL,
    "StartsAtUtc" timestamp with time zone NOT NULL,
    PRIMARY KEY ("DistrictId", "ShiftId")
);
CREATE TABLE "ReleaseAuthorizations" (
    "DistrictId" integer NOT NULL,
    "ShiftId" bigint NOT NULL,
    "OperatorId" integer NOT NULL,
    "Enabled" boolean NOT NULL,
    PRIMARY KEY ("DistrictId", "ShiftId", "OperatorId"),
    FOREIGN KEY ("DistrictId", "ShiftId") REFERENCES "Shifts" ("DistrictId", "ShiftId")
);
CREATE INDEX "IX_ReleaseAuthorizations_DistrictId_ShiftId_Enabled"
    ON "ReleaseAuthorizations" ("DistrictId", "ShiftId", "Enabled");

-- Final check after backends 319 and 427 committed, result 0.
SELECT count(*) FROM "ReleaseAuthorizations"
WHERE "DistrictId" = 8 AND "ShiftId" = 514 AND "Enabled";
