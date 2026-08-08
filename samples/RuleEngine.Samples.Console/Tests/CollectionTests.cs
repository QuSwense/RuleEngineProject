using Microsoft.Extensions.Logging;
using RuleEngine.Core.Services;
using RuleEngine.Samples.Console.Inputs;

namespace RuleEngine.Samples.Console.Tests;

public static class CollectionTests
{
    public static async Task RunAsync(RuleExecutionService engine, ILogger logger)
    {
        logger.LogInformation("=== Collection Operations ===");

        var orders = new[]
        {
            new OrderItem { Status = "Paid", Amount = 50m },
            new OrderItem { Status = "Pending", Amount = 30m },
            new OrderItem { Status = "Paid", Amount = 70m }
        };
        var total = await engine.EvaluateByNameAsync<decimal>("SumPaidOrders",
            new() { ["orders"] = orders });
        logger.LogInformation("Total paid = {Total}", total.Result);

        var noPaid = new[] { new OrderItem { Status = "Pending", Amount = 30m } };
        total = await engine.EvaluateByNameAsync<decimal>("SumPaidOrders",
            new() { ["orders"] = noPaid });
        logger.LogInformation("No paid orders total = {Total}", total.Result);
    }
}