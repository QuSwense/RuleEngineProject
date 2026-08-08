using System.Reflection;

namespace RuleEngine.Core.Helpers;

public static class ParameterMapper
{
    public static Dictionary<string, object?> MapToDictionary(object? input)
    {
        if (input is null) return [];
        var type = input.GetType();
        var dict = new Dictionary<string, object?>();
        foreach (var prop in type.GetProperties(BindingFlags.Public | BindingFlags.Instance))
        {
            if (prop.CanRead)
                dict[prop.Name] = prop.GetValue(input);
        }
        return dict;
    }
}