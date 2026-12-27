A request-scoped EF Core 8.0 context uses SQL Server 2022. Invoices.Version is a database-generated rowversion. It changes whenever its row is updated, including an update only to Status. The HTTP layer supplies the decoded eight-byte strong If-Match token to the shown handler.

The API contract treats the ETag as a revision of the entire invoice. An invoice missing at initial read returns 404. For a loaded invoice with an unmet If-Match condition at write time, the API returns 412, even when the requested memo already matches. A successful memo edit returns 204. A concurrent deletion after the initial read is treated as an unmet precondition. The endpoint does not change Status.

Invoice 318 was shown with Version 0x00000000000004A1. A separate request then changed it from Draft to Issued. The memo request's initial SELECT saw 0x00000000000004A2 and Issued. A simplified SQL trace for that request is:

    UPDATE [Invoices] SET [Memo] = @memo
    OUTPUT INSERTED.[Version]
    WHERE [Id] = 318 AND [Version] = 0x00000000000004A1;

SQL returned zero rows. A later edit with If-Match 0x00000000000004A2 returned 204. The developer on call suggests replacing OriginalValue with the value just loaded from SQL Server so status-only changes will stop returning 412.
