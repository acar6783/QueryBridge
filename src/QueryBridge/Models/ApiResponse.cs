namespace QueryBridge.Models;

public sealed class ApiResponse<T>
{
    public T? Result { get; set; }

    public List<string> Errors { get; } = new();

    public bool Success => Errors.Count == 0;
}