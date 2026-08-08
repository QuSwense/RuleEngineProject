using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using RuleEngine.Core.Services;
using RuleEngine.Samples.Console.Inputs;

namespace RuleEngine.Samples.Console.Tests;

public static class TransformationTests
{
    public static async Task RunAsync(RuleExecutionService engine, ILogger logger)
    {
        logger.LogInformation("=== Object Transformation ===");

        var user = new UserInput { FirstName = "John", LastName = "Doe", Age = 30 };
        var result = await engine.EvaluateByNameAsync<IDictionary<string, object?>>(
            "CreateUserObject", user);

        if (result.Success && result.Result is not null)
        {
            var fullName = result.Result["FullName"]?.ToString();
            var age = result.Result["Age"];
            logger.LogInformation("FullName: {FullName}, Age: {Age}", fullName, age);
        }
        else
        {
            logger.LogWarning("Object creation failed: {Error}", result.ErrorMessage);
        }
    }
}