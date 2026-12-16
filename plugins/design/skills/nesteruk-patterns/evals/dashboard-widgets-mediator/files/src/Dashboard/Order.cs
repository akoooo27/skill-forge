namespace Dashboard;

public sealed record Order(int Id, string Region, DateOnly Day, decimal Amount);
