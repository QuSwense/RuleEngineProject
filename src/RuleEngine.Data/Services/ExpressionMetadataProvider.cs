using RuleEngine.Core.Interfaces;
using RuleEngine.Data.Repositories;

namespace RuleEngine.Data.Services;

public class ExpressionMetadataProvider(ExpressionRepository expressionRepo)
    : IExpressionMetadataProvider
{
    public async Task<ExpressionMetadata?> GetByNameAsync(string name)
    {
        var entity = await expressionRepo.GetByNameAsync(name);
        if (entity is null) return null;

        // Load parameters separately (no LoadWith needed)
        var parameters = await expressionRepo.GetParametersAsync(entity.Id);

        string cleanExpression = StripAtPrefix(entity.ExpressionText);

        var parameterInfos = parameters
            .OrderBy(p => p.SortOrder)
            .Select(p => new ParameterInfo(
                StripAtPrefix(p.ParameterName),
                p.DataType,
                p.IsRequired,
                p.DefaultValue))
            .ToList();

        return new ExpressionMetadata(
            entity.Name,
            cleanExpression,
            entity.Version,
            parameterInfos);
    }

    private static string StripAtPrefix(string input)
        => input.Replace("@", "");
}