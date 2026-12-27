CREATE TABLE "DocumentAudiences" (
    "TenantId" uuid NOT NULL,
    "DocumentId" bigint NOT NULL,
    "AudienceId" bigint NOT NULL,
    PRIMARY KEY ("TenantId", "DocumentId", "AudienceId"),
    FOREIGN KEY ("TenantId", "DocumentId") REFERENCES "Documents" ("TenantId", "Id"),
    FOREIGN KEY ("TenantId", "AudienceId") REFERENCES "Audiences" ("TenantId", "Id")
);

INSERT INTO "DocumentAudiences" ("TenantId", "DocumentId", "AudienceId")
SELECT "TenantId", "Id", "AudienceId" FROM "Documents"
WHERE "AudienceId" IS NOT NULL
ON CONFLICT DO NOTHING;
