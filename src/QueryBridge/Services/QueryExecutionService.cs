using Dapper;
using QueryBridge.Models;

namespace QueryBridge.Services;

public sealed class QueryExecutionService
{
    private readonly DbConnectionFactory _connectionFactory;
    private readonly SqlSafetyValidator _sqlSafetyValidator;

    public QueryExecutionService(DbConnectionFactory connectionFactory, SqlSafetyValidator sqlSafetyValidator)
    {
        _connectionFactory = connectionFactory;
        _sqlSafetyValidator = sqlSafetyValidator;
    }

    public async Task<List<object>> QueryAsync(LoginRequest login, string sql, CancellationToken cancellationToken)
    {
        _sqlSafetyValidator.ValidateReadOnly(sql);

        await using var connection = _connectionFactory.CreateConnection(login);
        await connection.OpenAsync(cancellationToken);

        var rows = await connection.QueryAsync(sql, commandTimeout: _connectionFactory.CommandTimeout);
        return rows.Cast<object>().ToList();
    }

    public async Task<int> ExecuteAsync(LoginRequest login, string sql, CancellationToken cancellationToken)
    {
        await using var connection = _connectionFactory.CreateConnection(login);
        await connection.OpenAsync(cancellationToken);

        return await connection.ExecuteAsync(new CommandDefinition(sql, commandTimeout: _connectionFactory.CommandTimeout, cancellationToken: cancellationToken));
    }
}