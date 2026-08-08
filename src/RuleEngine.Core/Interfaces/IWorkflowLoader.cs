namespace RuleEngine.Core.Interfaces;

public record WorkflowDefinition(
    string WorkflowName,
    string WorkflowDefinitionJson
);

public interface IWorkflowLoader
{
    Task<WorkflowDefinition?> GetWorkflowAsync(string workflowName);
}