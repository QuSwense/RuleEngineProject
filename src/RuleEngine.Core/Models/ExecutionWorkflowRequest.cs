namespace RuleEngine.Core.Models;

public record ExecutionWorkflowRequest(
    string WorkflowName,
    Dictionary<string, object?>? Inputs = null
)
{
    public Dictionary<string, object?> Inputs { get; init; } = Inputs ?? [];
}