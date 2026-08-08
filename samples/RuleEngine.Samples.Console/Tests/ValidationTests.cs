using Microsoft.Extensions.Logging;
using RuleEngine.Core.Services;
using RuleEngine.Samples.Console.Inputs;

namespace RuleEngine.Samples.Console.Tests;

public static class ValidationTests
{
    public static async Task RunAsync(RuleExecutionService engine, ILogger logger)
    {
        logger.LogInformation("=== Validation Tests ===");

        var valid = new CustomerInput { Age = 20, Country = "US" };
        var result = await engine.EvaluateByNameAsync<bool>("ValidateCustomer", valid);
        logger.LogInformation("Customer (20, US) valid? {Result}", result.Result);

        var underage = new CustomerInput { Age = 16, Country = "US" };
        result = await engine.EvaluateByNameAsync<bool>("ValidateCustomer", underage);
        logger.LogInformation("Customer (16, US) valid? {Result}", result.Result);

        var wrongCountry = new CustomerInput { Age = 25, Country = "CA" };
        result = await engine.EvaluateByNameAsync<bool>("ValidateCustomer", wrongCountry);
        logger.LogInformation("Customer (25, CA) valid? {Result}", result.Result);
    }
}