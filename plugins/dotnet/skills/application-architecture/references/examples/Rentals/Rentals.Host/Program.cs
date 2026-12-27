using System.Globalization;
using Rentals.Core;
using Rentals.Host;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

var unit = new EquipmentUnit("camera-1", "Cinema camera", 120m, 0.25m);
var store = new InMemoryRentalStore([unit]);
var payments = new SimulatedPaymentGateway();
var rentals = new RentalApplication(store, payments);
var booking = await rentals.BookAsync("demo-request-001", unit, new RentalPeriod(new DateOnly(2027, 4, 10), new DateOnly(2027, 4, 13)));

Console.WriteLine($"{booking.Unit.Name} {booking.Period.Start:yyyy-MM-dd} to {booking.Period.EndExclusive:yyyy-MM-dd}");
Console.WriteLine($"Rental ${booking.Price.RentalCharge:0.00}  Deposit ${booking.Price.Deposit:0.00}  Status {booking.Status}");
