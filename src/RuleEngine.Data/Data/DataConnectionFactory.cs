using LinqToDB;
using LinqToDB.Data;
using Microsoft.Extensions.Options;
using RuleEngine.Data.Options;

namespace RuleEngine.Data.Data;

public class DataConnectionFactory(IOptions<ConnectionStringOptions> options)
{
    private readonly DataOptions _options = new DataOptions()
            .UseSqlServer(options.Value.RuleEngineDb);

    public DataConnection CreateConnection() => new(_options);
}