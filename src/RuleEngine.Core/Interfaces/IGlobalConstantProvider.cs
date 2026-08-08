namespace RuleEngine.Core.Interfaces;

public record GlobalConstantValue(
    string Name,
    object? Value
);

public interface IGlobalConstantProvider
{
    Task<IEnumerable<GlobalConstantValue>> GetAllAsync();
    Task<GlobalConstantValue?> GetByNameAsync(string name);
}