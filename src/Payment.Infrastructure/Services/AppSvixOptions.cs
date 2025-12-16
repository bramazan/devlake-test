namespace Payment.Infrastructure.Services;

public class AppSvixOptions
{
    public const string SectionName = "Svix";
    public string ApiKey { get; set; } = string.Empty;
    public string Url { get; set; } = "https://api.svix.com";
}
