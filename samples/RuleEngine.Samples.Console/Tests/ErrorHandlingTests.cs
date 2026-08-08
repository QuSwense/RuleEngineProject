using Microsoft.Extensions.Logging;
using RuleEngine.Core.Services;

namespace RuleEngine.Samples.Console.Tests;

/// <summary>
/// Verifies how the engine handles missing expressions, wrong types, etc.
/// </summary>
public static class ErrorHandlingTests
{
    public static async Task RunAsync(RuleExecutionService engine, ILogger logger)
    {
        logger.LogInformation("=== Error Handling ===");

        // 7.1 – Expression not found
        var result = await engine.EvaluateByNameAsync<bool>("NonExistent", new());
        logger.LogInformation("Missing expression: Success={Success}, Error={Error}",
            result.Success, result.ErrorMessage);

        // 7.2 – Wrong return type requested
        var badType = await engine.EvaluateByNameAsync<int>("ValidateCustomer",
            new() { ["customer"] = new { Age = 20, Country = "US" } });
        logger.LogInformation("Wrong return type: Success={Success}, Error={Error}",
            badType.Success, badType.ErrorMessage);
    }
}