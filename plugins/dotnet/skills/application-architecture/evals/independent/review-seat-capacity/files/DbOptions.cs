// SQL Server default isolation level is READ COMMITTED. No event row is locked by Reserve.
public sealed class DbOptions { public string IsolationLevel => "READ COMMITTED"; }
