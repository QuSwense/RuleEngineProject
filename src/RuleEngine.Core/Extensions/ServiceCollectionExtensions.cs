using Microsoft.Extensions.DependencyInjection;
using RuleEngine.Core.Services;

namespace RuleEngine.Core.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddRuleEngineCore(this IServiceCollection services)
    {
        services.AddSingleton<ExpressionEngineService>();
        services.AddScoped<WorkflowExecutionService>();
        services.AddScoped<RuleExecutionService>();
        return services;
    }
}