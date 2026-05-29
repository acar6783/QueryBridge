namespace QueryBridge.Models;

public sealed class DatabaseOptions
{
    public DatabaseType DatabaseType { get; set; } = DatabaseType.Oracle;

    public int CommandTimeout { get; set; } = 720;

    public ConnectionProfile MsSql { get; set; } = new();

    public ConnectionProfile MySql { get; set; } = new();

    public ConnectionProfile Oracle { get; set; } = new();
}

public sealed class ConnectionProfile
{
    public string Server { get; set; } = string.Empty;

    public int? Port { get; set; }

    public string Database { get; set; } = string.Empty;

    public string Username { get; set; } = string.Empty;

    public string Password { get; set; } = string.Empty;

    public int Timeout { get; set; } = 30;
}