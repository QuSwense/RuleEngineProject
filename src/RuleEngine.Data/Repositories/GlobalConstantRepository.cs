using LinqToDB;
using LinqToDB.Async;
using RuleEngine.Data.Data;
using RuleEngine.Data.Entities;

namespace RuleEngine.Data.Repositories;

public class GlobalConstantRepository(DataConnectionFactory connectionFactory)
    : Repository<GlobalConstant>(connectionFactory)
{
    public async Task<GlobalConstant?> GetByNameAsync(string name)
    {
        using var db = _connectionFactory.CreateConnection();
        return await db.GetTable<GlobalConstant>()
            .FirstOrDefaultAsync(c => c.Name == name && !c.IsDeleted);
    }
}