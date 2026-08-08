namespace RuleEngine.Core.Models;

public record ExpressionResult<T>
{
    public bool Success { get; init; }
    public T? Result { get; init; }
    public string? ErrorMessage { get; init; }
    public List<string> TraceLog { get; init; } = [];

    public static ExpressionResult<T> Ok(T result) => new() { Success = true, Result = result };
    public static ExpressionResult<T> Fail(string error) => new() { Success = false, ErrorMessage = error };
}