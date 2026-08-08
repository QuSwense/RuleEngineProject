using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using RuleEngine.Core.Extensions;
using RuleEngine.Core.Services;
using RuleEngine.Data.Extensions;
using RuleEngine.Samples.Console.Tests;

namespace RuleEngine.Samples.Console;

class Program
{
    static async Task Main(string[] args)
    {
        var configuration = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json", optional: false)
            .Build();

        var services = new ServiceCollection();
        services.AddLogging(b => b.AddConsole().SetMinimumLevel(LogLevel.Information));
        services.AddRuleEngineData(configuration);
        services.AddRuleEngineCore();

        var provider = services.BuildServiceProvider();
        var logger = provider.GetRequiredService<ILogger<Program>>();
        var engine = provider.GetRequiredService<RuleExecutionService>();

        logger.LogInformation("Starting Rule Engine test suite...");

        try
        {
            await ValidationTests.RunAsync(engine, logger);
            await CalculationTests.RunAsync(engine, logger);
            await ComplexLogicTests.RunAsync(engine, logger);
            await TransformationTests.RunAsync(engine, logger);
            await CollectionTests.RunAsync(engine, logger);
            await WorkflowTests.RunAsync(engine, logger);
            await ErrorHandlingTests.RunAsync(engine, logger);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Test suite failed unexpectedly.");
        }

        logger.LogInformation("All tests completed.");
    }
}