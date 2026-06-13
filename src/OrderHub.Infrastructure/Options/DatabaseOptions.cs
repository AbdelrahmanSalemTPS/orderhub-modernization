namespace OrderHub.Infrastructure.Options;

public sealed class DatabaseOptions
{
    public const string SectionName = "OrderHub:Database";

    public string ConnectionString { get; set; } = string.Empty;
}
