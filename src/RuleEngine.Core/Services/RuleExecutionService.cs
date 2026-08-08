using Microsoft.Extensions.Logging;
using RuleEngine.Core.Helpers;
using RuleEngine.Core.Interfaces;
using RuleEngine.Core.Models;

namespace RuleEngine.Core.Services;

public class RuleExecutionService(
    IExpressionMetadataProvider expressionProvider,
    IGlobalConstantProvider constantProvider,
    ExpressionEngineService expressionEngine,
    WorkflowExecutionService workflowEngine,
    ILogger<RuleExecutionService> logger)
{
    public async Task<ExpressionResult<T>> EvaluateByNameAsync<T>(
        string expressionName,
        Dictionary<string, object?> userParameters)
    {
        var metadata = await expressionProvider.GetByNameAsync(expressionName);
        if (metadata is null)
            return ExpressionResult<T>.Fail($"Expression '{expressionName}' not found.");

        // Build final parameter dictionary
        Dictionary<string, object?> finalParams;

        if (metadata.Parameters.Count > 0)
        {
            // Use declared parameters, filling missing ones from constants / defaults
            finalParams = new Dictionary<string, object?>();
            foreach (var paramInfo in metadata.Parameters)
            {
                if (userParameters.TryGetValue(paramInfo.Name, out var userValue))
                {
                    finalParams[paramInfo.Name] = userValue;
                }
                else
                {
                    var constant = await constantProvider.GetByNameAsync(paramInfo.Name);
                    if (constant is not null)
                    {
                        finalParams[paramInfo.Name] = constant.Value;
                    }
                    else if (paramInfo.DefaultValue is not null)
                    {
                        finalParams[paramInfo.Name] = ConvertDefaultValue(paramInfo.DefaultValue, paramInfo.DataType);
                    }
                    else if (paramInfo.IsRequired)
                    {
                        return ExpressionResult<T>.Fail($"Parameter '{paramInfo.Name}' is required but not provided.");
                    }
                }
            }
        }
        else
        {
            // No metadata parameters → use whatever the caller supplied (backward compatibility)
            finalParams = new Dictionary<string, object?>(userParameters);
        }

        logger.LogInformation("Evaluating '{Name}' v{Version}", metadata.Name, metadata.Version);
        return await expressionEngine.EvaluateAsync<T>(metadata.CleanExpressionText, finalParams);
    }

    public async Task<List<RulesEngine.Models.RuleResultTree>?> ExecuteWorkflowByNameAsync(
        string workflowName,
        object? input = null)
    {
        logger.LogInformation("Executing workflow '{WorkflowName}'", workflowName);
        return await workflowEngine.ExecuteWorkflowAsync(workflowName, input);
    }

    public async Task<ExpressionResult<TResult>> EvaluateByNameAsync<TResult>(
        string expressionName,
        object? input)                              // <-- POCO input
    {
        var userParameters = ParameterMapper.MapToDictionary(input);
        return await EvaluateByNameAsync<TResult>(expressionName, userParameters);
    }

    public bool ValidateExpression(string expression, Type expectedReturnType)
        => expressionEngine.Validate(expression, expectedReturnType);

    private static object? ConvertDefaultValue(string value, string dataType) => dataType switch
    {
        "System.Int32" => int.Parse(value),
        "System.Decimal" => decimal.Parse(value),
        "System.Double" => double.Parse(value),
        "System.Boolean" => bool.Parse(value),
        _ => value
    };
}