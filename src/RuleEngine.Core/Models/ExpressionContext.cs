namespace RuleEngine.Core.Models;

public record ExpressionContext
{
    public string ExpressionText { get; init; } = string.Empty;
    public Dictionary<string, object?> Parameters { get; init; } = [];
    public Dictionary<string, object?> Constants { get; init; } = [];
    public Dictionary<string, object?> Variables { get; init; } = [];
}