namespace Fulmar.Notifications.Contracts;
public interface IEmailDispatch
{
    Task SendAsync(string recipient, string subject, string body, CancellationToken cancellationToken);
}
