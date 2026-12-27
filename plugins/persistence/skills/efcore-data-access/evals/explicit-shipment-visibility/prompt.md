Review the EF Core design for a shipment list. Describe the minimum read-only code change you would propose, the expected SQL shape, and how you would verify it. Please don't modify the application or schema.

Contract: return every non-voided shipment for the caller's tenant with one row per shipment. Show the customer's public display name if that customer is active. Show null for archived customers. Customer legal names and archived customers' names must not be returned. The foreign key remains mandatory in storage because all shipments have a real owning customer, even after archival. Existing customer screens and admin tools must keep their current global filter behavior.

Deployed EF Core 8 model and query:

    Shipment key (TenantId, Id)
    Shipment customer FK (TenantId, CustomerNumber)
    Customer alternate key (TenantId, CustomerNumber)
    Shipment filter s => s.TenantId == TenantId && !s.IsVoided
    Customer filter c => c.TenantId == TenantId && !c.IsArchived
    Shipment.Customer is a required relationship mapped to the FK above.

    var shipments = await db.Shipments.OrderBy(s => s.Id)
        .Include(s => s.Customer).ToListAsync();
    return shipments.Select(s => new Row(s.Id, s.Customer.PublicDisplayName));

The count query against the filtered Shipments root reports 2. The list currently returns 1. The captured command includes an INNER JOIN to a customer subquery filtered by the customer global filter. An admin diagnostic earlier in the request loaded an archived customer into the same context as a tracked entity using IgnoreQueryFilters. One proposed patch removes Include and reads the navigation after materialization. The user-facing route cannot rely on what diagnostics already loaded or on lazy loading. A teammate suggested selective named-filter disabling; this EF Core 8 deployment only supports IgnoreQueryFilters disabling all filters on the query.

    Tenant Shipment Customer Voided   Tenant Customer Archived PublicName      LegalName
    A      10       14       false    A      14       true     Acorn East      Acorn East LLC
    A      11       15       false    A      15       false    Birch North     Birch North Holdings
    A      12       15       true     B      14       false    Other Tenant    Other Tenant Ltd
    B      10       14       false

Explain the one-versus-two discrepancy and what the tenant A response should contain. Give an EF query shape that holds with or without the tracked archived entity, preserves the required relationship, avoids unintended reads outside the caller's scope, and is supported by the deployed version. The surrounding service already validates the tenant binding for the context.
