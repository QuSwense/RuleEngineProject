namespace RuleEngine.Core.Helpers;

public class ObjectBuilder
{
    private readonly Dictionary<string, object?> _dict = new();

    public ObjectBuilder Add(string key, object? value)
    {
        _dict[key] = value;
        return this;
    }

    public IDictionary<string, object?> Build() => _dict;
}