namespace Harbr.Infrastructure.Persistence.Configurations;

public class ExternalApiOptions
{
  public const string SectionName = "SendGrid";
  public required string ApiKey { get; set; }
  public required string FromEmail { get; set; }
  public required string FromName { get; set; }
}
