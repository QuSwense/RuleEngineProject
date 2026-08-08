using LinqToDB;
using LinqToDB.Async;
using RuleEngine.Data.Data;
using RuleEngine.Data.Entities;

namespace RuleEngine.Data.Repositories;

public class ExpressionRepository(DataConnectionFactory connectionFactory)
    : Repository<Expression>(connectionFactory)
{
    public async Task<Expression?> GetByNameAsync(string name)
    {
        using var db = _connectionFactory.CreateConnection();
        return await db.GetTable<Expression>()
            .FirstOrDefaultAsync(e => e.Name == name && !e.IsDeleted);
    }

    public async Task<IEnumerable<Expression>> GetByCategoryAsync(int categoryId)
    {
        using var db = _connectionFactory.CreateConnection();
        return await db.GetTable<Expression>()
            .Where(e => e.CategoryId == categoryId && !e.IsDeleted)
            .ToListAsync();
    }

    public async Task<IEnumerable<Expression>> GetActiveAsync()
    {
        using var db = _connectionFactory.CreateConnection();
        return await db.GetTable<Expression>()
            .Where(e => e.Status == "Active" && !e.IsDeleted)
            .ToListAsync();
    }

    public async Task<IEnumerable<ExpressionParameter>> GetParametersAsync(int expressionId)
    {
        using var db = _connectionFactory.CreateConnection();
        return await db.GetTable<ExpressionParameter>()
            .Where(p => p.ExpressionId == expressionId)
            .OrderBy(p => p.SortOrder)
            .ToListAsync();
    }
}