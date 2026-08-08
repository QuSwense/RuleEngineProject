using RuleEngine.Core.Interfaces;
using RuleEngine.Data.Repositories;

namespace RuleEngine.Data.Services;

public class GlobalConstantProvider(GlobalConstantRepository constantRepo) : IGlobalConstantProvider
{
    public async Task<IEnumerable<GlobalConstantValue>> GetAllAsync()
    {
        var constants = await constantRepo.GetAllAsync();
        return constants.Select(c => new GlobalConstantValue(
            c.Name,
            ConvertConstantValue(c.Value, c.DataType)
        ));
    }

    public async Task<GlobalConstantValue?> GetByNameAsync(string name)
    {
        var entity = await constantRepo.GetByNameAsync(name);
        if (entity is null) return null;
        return new GlobalConstantValue(
            entity.Name,
            ConvertConstantValue(entity.Value, entity.DataType)
        );
    }

    private static object? ConvertConstantValue(string value, string dataType) => dataType switch
    {
        "System.Int32" => int.Parse(value),
        "System.Decimal" => decimal.Parse(value),
        "System.Double" => double.Parse(value),
        "System.Boolean" => bool.Parse(value),
        _ => value
    };
}