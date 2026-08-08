using System.Text.Json;
using Microsoft.Extensions.Logging;
using RuleEngine.Core.Interfaces;
using RulesEngine.Models;            // Workflow, RuleResultTree

namespace RuleEngine.Core.Services;

public class WorkflowExecutionService(
    IWorkflowLoader workflowLoader,
    ILogger<WorkflowExecutionService> logger)
{
    public async Task<List<RuleResultTree>?> ExecuteWorkflowAsync(
        string workflowName,
        object? input = null)
    {
        var definition = await workflowLoader.GetWorkflowAsync(workflowName);
        if (definition is null)
        {
            logger.LogWarning("Workflow '{WorkflowName}' not found", workflowName);
            return null;
        }

        try
        {
            var workflows = JsonSerializer.Deserialize<List<Workflow>>(
                definition.WorkflowDefinitionJson,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            if (workflows is null || workflows.Count == 0)
                throw new InvalidOperationException("Empty workflow definition");

            Workflow[] workflowArray = [.. workflows];

            // Create engine WITHOUT logger (not a valid parameter)
            var engine = new RulesEngine.RulesEngine(workflowArray);

            // Execute: first parameter is workflowName, then params object[] inputs
            var result = await engine.ExecuteAllRulesAsync(workflowName, input ?? new { });
            return result;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to execute workflow '{WorkflowName}'", workflowName);
            return null;
        }
    }
}