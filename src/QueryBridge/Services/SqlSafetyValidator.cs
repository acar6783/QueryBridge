using System.Text.RegularExpressions;

namespace QueryBridge.Services;

public sealed class SqlSafetyValidator
{
    private static readonly Regex QueryStartRegex = new(@"^\s*(select\b|with\b)", RegexOptions.IgnoreCase | RegexOptions.Compiled | RegexOptions.Singleline);
    private static readonly Regex SelectRegex = new(@"\bselect\b", RegexOptions.IgnoreCase | RegexOptions.Compiled | RegexOptions.Singleline);
    private static readonly Regex ForbiddenRegex = new(@"\b(insert|update|delete|merge|drop|alter|create|truncate|exec|execute|call|grant|revoke|commit|rollback|begin|declare|replace|upsert|lock|for\s+update|into)\b", RegexOptions.IgnoreCase | RegexOptions.Compiled | RegexOptions.Singleline);

    public void ValidateReadOnly(string sql)
    {
        if (string.IsNullOrWhiteSpace(sql))
        {
            throw new ArgumentException("SQL is required.");
        }

        var normalizedSql = sql.Trim().TrimEnd(';').Trim();
        if (string.IsNullOrWhiteSpace(normalizedSql))
        {
            throw new ArgumentException("SQL is required.");
        }

        if (normalizedSql.Contains("--") || normalizedSql.Contains("/*") || normalizedSql.Contains("*/"))
        {
            throw new ArgumentException("Comments are not allowed in readonly queries.");
        }

        if (normalizedSql.Contains(';'))
        {
            throw new ArgumentException("Only a single readonly SELECT statement is allowed.");
        }

        if (!QueryStartRegex.IsMatch(normalizedSql) || !SelectRegex.IsMatch(normalizedSql))
        {
            throw new ArgumentException("Only readonly SELECT queries are allowed.");
        }

        if (ForbiddenRegex.IsMatch(normalizedSql))
        {
            throw new ArgumentException("Readonly query validation blocked a potentially unsafe SQL statement.");
        }
    }
}