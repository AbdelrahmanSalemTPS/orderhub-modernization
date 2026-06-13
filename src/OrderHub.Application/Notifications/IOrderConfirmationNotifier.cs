namespace OrderHub.Application.Notifications;

public interface IOrderConfirmationNotifier
{
    Task SendAsync(
        string parentEmail,
        decimal subtotal,
        CancellationToken cancellationToken = default);
}
