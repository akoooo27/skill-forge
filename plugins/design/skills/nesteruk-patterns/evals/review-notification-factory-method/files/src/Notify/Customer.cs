namespace Notify;

public sealed record Customer(string Name, string Email, string Phone, string? DeviceToken, NotificationChannel Preferred);
