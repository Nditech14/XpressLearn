using System;
using Dapper;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using XpressLearn.Core.Interfaces;
using XpressLearn.Domain.Entities;
using XpressLearn.Infrastructure.Data;

namespace XpressLearn.Infrastructure.Repositories
{
    public abstract class GenericRepository<T> : IGenericRepository<T> where T : BaseEntity
{
    protected readonly IDbConnectionFactory _db;

    protected abstract string TableName       { get; }
    protected abstract string SpGetAll        { get; }
    protected abstract string SpGetById       { get; }
    protected abstract string SpCreate        { get; }
    protected abstract string SpUpdate        { get; }
    protected abstract string SpDelete        { get; }
 
    // Subclass supplies the parameters for INSERT/UPDATE
    protected abstract object CreateParams(T entity);
    protected abstract object UpdateParams(T entity);
 
    protected GenericRepository(IDbConnectionFactory db) => _db = db;
 
    public async Task<IEnumerable<T>> GetAllAsync()
    {
        using var conn = _db.CreateConnection();
        return await conn.QueryAsync<T>(SpGetAll, commandType: System.Data.CommandType.StoredProcedure);
    }
 
    public async Task<T?> GetByIdAsync(int id)
    {
        using var conn = _db.CreateConnection();
        return await conn.QueryFirstOrDefaultAsync<T>(
            SpGetById,
            new { Id = id },
            commandType: System.Data.CommandType.StoredProcedure);
    }
 
    public async Task<int> CreateAsync(T entity)
    {
        using var conn = _db.CreateConnection();
        return await conn.ExecuteScalarAsync<int>(
            SpCreate,
            CreateParams(entity),
            commandType: System.Data.CommandType.StoredProcedure);
    }
 
    public async Task UpdateAsync(T entity)
    {
        using var conn = _db.CreateConnection();
        await conn.ExecuteAsync(
            SpUpdate,
            UpdateParams(entity),
            commandType: System.Data.CommandType.StoredProcedure);
    }
 
    public async Task DeleteAsync(int id)
    {
        using var conn = _db.CreateConnection();
        await conn.ExecuteAsync(
            SpDelete,
            new { Id = id },
            commandType: System.Data.CommandType.StoredProcedure);
    }
 
    public async Task<bool> ExistsAsync(int id)
    {
        using var conn = _db.CreateConnection();
        var count = await conn.ExecuteScalarAsync<int>(
            $"SELECT COUNT(1) FROM {TableName} WHERE Id = @Id", new { Id = id });
        return count > 0;
    }
}
}
