using RuleEngine.Core.Interfaces;
using RuleEngine.Data.Repositories;

namespace RuleEngine.Data.Services;

public class WorkflowLoader(ExecutionWorkflowRepository workflowRepo) : IWorkflowLoader
{
    public async Task<WorkflowDefinition?> GetWorkflowAsync(string workflowName)
    {
        var entity = await workflowRepo.GetByNameAsync(workflowName);
        if (entity is null) return null;

        return new WorkflowDefinition(
            entity.Name,
            entity.WorkflowDefinition
        );
    }
}