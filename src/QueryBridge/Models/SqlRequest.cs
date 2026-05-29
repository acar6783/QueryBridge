using System.ComponentModel.DataAnnotations;

namespace QueryBridge.Models;

public sealed class SqlRequest
{
    [Required]
    public string Username { get; set; } = string.Empty;

    [Required]
    public string Password { get; set; } = string.Empty;

    [Required]
    public string Sql { get; set; } = string.Empty;
}