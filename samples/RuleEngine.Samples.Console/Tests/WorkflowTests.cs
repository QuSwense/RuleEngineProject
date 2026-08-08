using Microsoft.Extensions.Logging;
using RuleEngine.Core.Services;

namespace RuleEngine.Samples.Console.Tests;

/// <summary>
/// Shows multi-rule workflow execution using Microsoft Rules Engine.
/// </summary>
public static class WorkflowTests
{
    public static async Task RunAsync(RuleExecutionService engine, ILogger logger)
    {
        logger.LogInformation("=== Workflow Tests ===");

        // 6.1 – Order amount exceeds max limit (workflow rule fails)
        var order = new { OrderAmount = 15000 };
        var results = await engine.ExecuteWorkflowByNameAsync("OrderValidationWorkflow", order);
        if (results != null)
        {
            foreach (var rule in results)
            {
                logger.LogInformation("Rule '{RuleName}' success: {Success}, Error: {Error}",
                    rule.Rule.RuleName, rule.IsSuccess, rule.ExceptionMessage);
            }
        }
    }
}