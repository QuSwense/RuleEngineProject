using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using RuleEngine.Data.Context;
using RuleEngine.Data.Data;
using RuleEngine.Data.Interfaces;
using RuleEngine.Data.Options;
using RuleEngine.Data.Repositories;
using RuleEngine.Data.Services;
using RuleEngine.Core.Interfaces;

namespace RuleEngine.Data.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddRuleEngineData(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.Configure<ConnectionStringOptions>(
            configuration.GetSection(ConnectionStringOptions.SectionName));

        services.AddDbContext<RuleEngineDbContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("RuleEngineDb")));

        services.AddSingleton<DataConnectionFactory>();

        services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
        services.AddScoped<ExpressionRepository>();
        services.AddScoped<GlobalConstantRepository>();
        services.AddScoped<ExecutionWorkflowRepository>();
        services.AddScoped<IWorkflowLoader, WorkflowLoader>();

        services.AddScoped<IExpressionMetadataProvider, ExpressionMetadataProvider>();
        services.AddScoped<IGlobalConstantProvider, GlobalConstantProvider>();
        services.AddScoped<IWorkflowLoader, WorkflowLoader>();

        return services;
    }
}