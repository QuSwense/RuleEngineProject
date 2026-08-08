namespace RuleEngine.Data.Options;

public class ConnectionStringOptions
{
    public const string SectionName = "ConnectionStrings";
    public string RuleEngineDb { get; set; } = string.Empty;
}