namespace RuleEngine.Core.Interfaces;

public record ParameterInfo(
    string Name,
    string DataType,
    bool IsRequired,
    string? DefaultValue
);

public record ExpressionMetadata(
    string Name,
    string CleanExpressionText,     // no @, ready to parse
    int Version,
    IReadOnlyList<ParameterInfo> Parameters   // required parameters for this expression
);

public interface IExpressionMetadataProvider
{
    Task<ExpressionMetadata?> GetByNameAsync(string name);
}