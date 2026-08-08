using LinqToDB;
using LinqToDB.Async;
using RuleEngine.Data.Data;
using RuleEngine.Data.Entities;

namespace RuleEngine.Data.Repositories;

public class ExecutionWorkflowRepository(DataConnectionFactory connectionFactory)
    : Repository<ExecutionWorkflow>(connectionFactory)
{
    public async Task<ExecutionWorkflow?> GetByNameAsync(string name)
    {
        using var db = _connectionFactory.CreateConnection();
        return await db.GetTable<ExecutionWorkflow>()
            .FirstOrDefaultAsync(w => w.Name == name && !w.IsDeleted);
    }
}