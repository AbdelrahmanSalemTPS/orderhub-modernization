namespace OrderHub.Application.Payments;

public interface IPaymentIntentClient
{
    Task<bool> CreateIntentAsync(
        decimal amount,
        string email,
        CancellationToken cancellationToken = default);
}
