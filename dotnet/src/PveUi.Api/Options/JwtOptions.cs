namespace PveUi.Api.Options;

public sealed class JwtOptions
{
    public const string SectionName = "Jwt";

    public string Issuer { get; init; } = "nice-pveui";

    public string Audience { get; init; } = "nice-pveui-clients";

    public string SigningKey { get; init; } = "please-change-this-signing-key-in-production";
}
