using System.Collections.Concurrent;
using DynamicExpresso;
using Microsoft.Extensions.Logging;
using RuleEngine.Core.Helpers;
using RuleEngine.Core.Models;

namespace RuleEngine.Core.Services;

public class ExpressionEngineService
{
    private readonly ILogger<ExpressionEngineService> _logger;
    private readonly ConcurrentDictionary<string, Lambda> _compiledCache = new();
    private readonly Interpreter _interpreter;

    public ExpressionEngineService(ILogger<ExpressionEngineService> logger)
    {
        _logger = logger;

        _interpreter = new Interpreter()
            .EnableReflection()
            .Reference(typeof(ObjectBuilder));

        _interpreter.SetFunction("ObjectBuilder", (Func<ObjectBuilder>)(() => new ObjectBuilder()));

        _interpreter.SetFunction(
            "SumPaid",
            (Func<IEnumerable<object>, string, string, string, decimal>)(
                (items, propertyName, targetValue, sumProperty) =>
                {
                    decimal sum = 0;
                    foreach (var item in items)
                    {
                        var itemType = item.GetType();
                        var prop1 = itemType.GetProperty(propertyName);
                        var prop2 = itemType.GetProperty(sumProperty);
                        if (prop1 == null || prop2 == null) continue;

                        var prop1Value = prop1.GetValue(item)?.ToString();
                        if (string.Equals(prop1Value, targetValue, StringComparison.OrdinalIgnoreCase))
                        {
                            if (prop2.GetValue(item) is decimal d)
                                sum += d;
                        }
                    }
                    return sum;
                }));
    }

    public ExpressionResult<T> Evaluate<T>(string expression, Dictionary<string, object?> parameters)
    {
        try
        {
            var parsedParams = parameters
                .Select(kvp => new Parameter(kvp.Key, kvp.Value?.GetType() ?? typeof(object), kvp.Value))
                .ToArray();

            var cacheKey = BuildCacheKey(expression, parsedParams);
            if (!_compiledCache.TryGetValue(cacheKey, out var compiled))
            {
                compiled = _interpreter.Parse(expression, parsedParams);
                _compiledCache[cacheKey] = compiled;
            }

            var raw = compiled.Invoke(parsedParams);

            if (raw is null)
            {
                if (default(T) is not null)
                    return ExpressionResult<T>.Fail("Expression returned null but expected non-nullable value type.");
                return ExpressionResult<T>.Ok(default!);
            }

            if (raw is T typed)
                return ExpressionResult<T>.Ok(typed);

            try
            {
                var converted = (T)Convert.ChangeType(raw, typeof(T));
                return ExpressionResult<T>.Ok(converted);
            }
            catch
            {
                return ExpressionResult<T>.Fail($"Cannot cast result of type {raw.GetType()} to {typeof(T)}");
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Expression evaluation failed");
            return ExpressionResult<T>.Fail(ex.Message);
        }
    }

    public async Task<ExpressionResult<T>> EvaluateAsync<T>(string expression, Dictionary<string, object?> parameters)
        => await Task.Run(() => Evaluate<T>(expression, parameters));

    public bool Validate(string expression, Type expectedReturnType, params Parameter[] knownParameters)
    {
        try
        {
            var parsed = _interpreter.Parse(expression, knownParameters);
            return expectedReturnType.IsAssignableFrom(parsed.ReturnType);
        }
        catch (Exception ex)
        {
            _logger.LogDebug(ex, "Expression validation failed");
            return false;
        }
    }

    private static string BuildCacheKey(string expression, IEnumerable<Parameter> parameters)
        => $"{expression}:::{string.Join("|", parameters.Select(p => $"{p.Name}:{p.Type}"))}";
}