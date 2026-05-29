namespace QueryBridge.Models;

public sealed class JwtOptions
{
    public string SecretKey { get; set; } = string.Empty;

    public int TokenLifetimeMinutes { get; set; } = 1440;
}