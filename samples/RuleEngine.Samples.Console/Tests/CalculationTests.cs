using Microsoft.Extensions.Logging;
using RuleEngine.Core.Services;
using RuleEngine.Samples.Console.Inputs;

namespace RuleEngine.Samples.Console.Tests;

public static class CalculationTests
{
    public static async Task RunAsync(RuleExecutionService engine, ILogger logger)
    {
        logger.LogInformation("=== Calculation Tests ===");

        // Test 1: auto‑load DefaultTaxRate constant
        var order = new OrderInput { Total = 100m };
        var tax = await engine.EvaluateByNameAsync<decimal>("CalculateTax", order);
        logger.LogInformation("Tax on 100 = {Tax}", tax.Result);

        // Test 2: explicit tax rate override
        var order2 = new OrderInput { Total = 100m };
        var customTax = await engine.EvaluateByNameAsync<decimal>("CalculateTax",
            new() { ["order"] = order2, ["DefaultTaxRate"] = 0.15m });
        logger.LogInformation("Tax on 100 with 15% override = {Tax}", customTax.Result);
    }
}