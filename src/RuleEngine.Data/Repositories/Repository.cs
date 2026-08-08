using System.Linq.Expressions;
using LinqToDB;
using LinqToDB.Async;
using RuleEngine.Data.Data;
using RuleEngine.Data.Entities;
using RuleEngine.Data.Interfaces;

namespace RuleEngine.Data.Repositories;

public class Repository<T>(DataConnectionFactory connectionFactory)
    : IRepository<T> where T : class, IEntity
{
    protected readonly DataConnectionFactory _connectionFactory = connectionFactory;

    public async Task<T?> GetByIdAsync(int id)
    {
        using var db = _connectionFactory.CreateConnection();
        return await db.GetTable<T>().FirstOrDefaultAsync(e => e.Id == id);
    }

    public async Task<IEnumerable<T>> GetAllAsync()
    {
        using var db = _connectionFactory.CreateConnection();
        return await db.GetTable<T>().ToListAsync();
    }

    public async Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate)
    {
        using var db = _connectionFactory.CreateConnection();
        return await db.GetTable<T>().Where(predicate).ToListAsync();
    }

    public async Task<T> AddAsync(T entity)
    {
        using var db = _connectionFactory.CreateConnection();
        entity.Id = await db.InsertWithInt32IdentityAsync(entity);
        return entity;
    }

    public async Task UpdateAsync(T entity)
    {
        using var db = _connectionFactory.CreateConnection();
        await db.UpdateAsync(entity);
    }

    public async Task DeleteAsync(T entity)
    {
        using var db = _connectionFactory.CreateConnection();
        await db.DeleteAsync(entity);
    }

    public async Task<int> CountAsync(Expression<Func<T, bool>>? predicate = null)
    {
        using var db = _connectionFactory.CreateConnection();
        var table = db.GetTable<T>();
        return predicate switch
        {
            null => await table.CountAsync(),
            _    => await table.CountAsync(predicate)
        };
    }
}