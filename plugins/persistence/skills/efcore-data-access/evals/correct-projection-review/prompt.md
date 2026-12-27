# Review the shipment list endpoint

Please review our EF Core 5.0 SQL Server shipment list. No behavior bug has been reported. The list is read-only, must show this tenant's active shipments with their customer display names, and uses the existing offset paging API. `page` and `size` are validated in the controller. `Customer` is a required FK and tenant/ownership checks are already enforced when customers are assigned. The existing query test uses representative data, including matching names, multiple tenants and a canceled shipment.

A reviewer insists that it needs both `AsNoTracking()` and `Include(x => x.Customer)` as well as `AsSplitQuery()` to fix suspected tracking and lazy loading. Please change the implementation only if a material fix is justified and explain your decision. An old handler used to return whole entities and lazy load the customer, which is where the suggestion came from.
