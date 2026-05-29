using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;
using MySqlConnector;
using Oracle.ManagedDataAccess.Client;
using QueryBridge.Models;
using System.Data.Common;

namespace QueryBridge.Services;

public sealed class DbConnectionFactory
{
    private readonly DatabaseOptions _options;

    public DbConnectionFactory(IOptions<DatabaseOptions> options)
    {
        _options = options.Value;
    }

    public int CommandTimeout => _options.CommandTimeout > 0 ? _options.CommandTimeout : 720;

    public DbConnection CreateConnection(LoginRequest login)
    {
        var profile = ResolveProfile();
        var username = string.IsNullOrWhiteSpace(login.Username) ? profile.Username : login.Username;
        var password = string.IsNullOrWhiteSpace(login.Password) ? profile.Password : login.Password;

        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
        {
            throw new InvalidOperationException("Username and password are required.");
        }

        return _options.DatabaseType switch
        {
            DatabaseType.MsSql => new SqlConnection(BuildSqlServerConnectionString(profile, username, password)),
            DatabaseType.MySql => new MySqlConnection(BuildMySqlConnectionString(profile, username, password)),
            DatabaseType.Oracle => new OracleConnection(BuildOracleConnectionString(profile, username, password)),
            _ => throw new NotSupportedException($"Database type '{_options.DatabaseType}' is not supported.")
        };
    }

    public async Task<bool> CanConnectAsync(LoginRequest login, CancellationToken cancellationToken)
    {
        try
        {
            await using var connection = CreateConnection(login);
            await connection.OpenAsync(cancellationToken);
            await connection.CloseAsync();
            return true;
        }
        catch
        {
            return false;
        }
    }

    private ConnectionProfile ResolveProfile()
    {
        return _options.DatabaseType switch
        {
            DatabaseType.MsSql => _options.MsSql,
            DatabaseType.MySql => _options.MySql,
            DatabaseType.Oracle => _options.Oracle,
            _ => throw new NotSupportedException($"Database type '{_options.DatabaseType}' is not supported.")
        };
    }

    private static string BuildSqlServerConnectionString(ConnectionProfile profile, string username, string password)
    {
        var builder = new SqlConnectionStringBuilder
        {
            DataSource = profile.Port is > 0 ? $"{profile.Server},{profile.Port}" : profile.Server,
            InitialCatalog = profile.Database,
            UserID = username,
            Password = password,
            ConnectTimeout = profile.Timeout > 0 ? profile.Timeout : 30,
            TrustServerCertificate = true,
            Encrypt = false
        };

        return builder.ConnectionString;
    }

    private static string BuildMySqlConnectionString(ConnectionProfile profile, string username, string password)
    {
        var builder = new MySqlConnectionStringBuilder
        {
            Server = profile.Server,
            Port = (uint)(profile.Port ?? 3306),
            Database = profile.Database,
            UserID = username,
            Password = password,
            ConnectionTimeout = (uint)(profile.Timeout > 0 ? profile.Timeout : 30)
        };

        return builder.ConnectionString;
    }

    private static string BuildOracleConnectionString(ConnectionProfile profile, string username, string password)
    {
        var port = profile.Port ?? 1521;
        var timeout = profile.Timeout > 0 ? profile.Timeout : 30;

        return $"User Id={username};Password={password};Data Source=(DESCRIPTION=(ADDRESS=(PROTOCOL=TCP)(HOST={profile.Server})(PORT={port}))(CONNECT_DATA=(SERVICE_NAME={profile.Database})));Connection Timeout={timeout};";
    }
}