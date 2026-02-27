namespace Backend.Infrastructure.Configuration;

public sealed class JwtSettings
{
    public const string SectionName = "Jwt";

    public string Key { get; init; } = string.Empty;
    public string Issuer { get; init; } = "Communicator";
    public string Audience { get; init; } = "CommunicatorClient";
    public int ExpiryHours { get; init; } = 8;
}
