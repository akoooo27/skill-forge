namespace Payments;

/// <summary>Append-only audit log required by compliance: every charge attempt must be recorded.</summary>
public interface IAuditLog
{
    void Record(string message);
}
