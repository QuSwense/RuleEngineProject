using Microsoft.Extensions.Logging;
using RuleEngine.Core.Services;
using RuleEngine.Samples.Console.Inputs;

namespace RuleEngine.Samples.Console.Tests;

public static class ComplexLogicTests
{
    public static async Task RunAsync(RuleExecutionService engine, ILogger logger)
    {
        logger.LogInformation("=== Complex Business Logic ===");

        var small = new RequestInput { Amount = 500 };
        var discounted = await engine.EvaluateByNameAsync<decimal>("ApplyDiscount", small);
        logger.LogInformation("Amount 500 -> {Discounted}", discounted.Result);

        var big = new RequestInput { Amount = 1200 };
        discounted = await engine.EvaluateByNameAsync<decimal>("ApplyDiscount", big);
        logger.LogInformation("Amount 1200 -> {Discounted}", discounted.Result);
    }
}