// Order has public byte[] RowVersion and the existing column is SQL Server rowversion.
// The GET encodes the token, and the POST DTO includes the string RowVersion field.
var order = await db.Orders.SingleOrDefaultAsync(
    row => row.Id == edit.OrderId && row.CustomerId == customerId, ct);
if (order is null)
    return NotFound();

order.ShipToLine1 = edit.ShipToLine1;
order.ShipToCity = edit.ShipToCity;
order.ShipToPostcode = edit.ShipToPostcode;
await db.SaveChangesAsync(ct);
return RedirectToAction("Details", new { id = order.Id });
