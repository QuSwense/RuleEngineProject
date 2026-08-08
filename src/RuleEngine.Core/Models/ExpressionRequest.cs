namespace RuleEngine.Core.Models;

public record ExpressionRequest(
    string ExpressionText,
    Dictionary<string, object?>? Parameters = null
)
{
    public Dictionary<string, object?> Parameters { get; init; } = Parameters ?? [];
}