using System.Net.Mail;
using Microsoft.Extensions.Options;
using OrderHub.Application.Notifications;
using OrderHub.Infrastructure.Options;

namespace OrderHub.Infrastructure.Notifications;

public sealed class SmtpOrderConfirmationNotifier : IOrderConfirmationNotifier
{
    private readonly SmtpOptions _smtpOptions;

    public SmtpOrderConfirmationNotifier(IOptions<SmtpOptions> smtpOptions)
    {
        _smtpOptions = smtpOptions.Value;
    }

    public Task SendAsync(
        string parentEmail,
        decimal subtotal,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        using var smtpClient = new SmtpClient(_smtpOptions.Host);
        smtpClient.Send(
            _smtpOptions.FromAddress,
            parentEmail,
            "Order confirmed",
            $"Your order total is £{subtotal}");

        return Task.CompletedTask;
    }
}
