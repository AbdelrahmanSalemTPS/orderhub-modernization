namespace OrderHub.Infrastructure.Options;

public sealed class SmtpOptions
{
    public const string SectionName = "OrderHub:Smtp";

    public string Host { get; set; } = string.Empty;
    public string FromAddress { get; set; } = "orders@brindleford.co.uk";
}
