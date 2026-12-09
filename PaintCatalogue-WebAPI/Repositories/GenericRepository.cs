using Microsoft.EntityFrameworkCore;
using PaintCatalogue_WebAPI.DataModel;
using PaintCatalogue_WebAPI.DataModel.Entities;
using PaintCatalogue_WebAPI.Repositories.Contracts;

namespace PaintCatalogue_WebAPI.Repositories;

internal class GenericRepository<TEntity, TKey> : IGenericRepository<TEntity, TKey> 
    where TEntity : class, IEntity<TKey>
{
    protected readonly DataModelContext _context;

    protected GenericRepository(DataModelContext context) => _context = context;

    public virtual IQueryable<TEntity> GetAll() => _context.Set<TEntity>().OrderBy(e => e.Id);

    public virtual Task<TEntity?> FindAsync(TKey key) => _context.Set<TEntity>().FindAsync(key).AsTask();

    public virtual async Task AddAsync(TEntity entity)
    {
        _context.Set<TEntity>().Add(entity);
        await _context.SaveChangesAsync();
    }

    public virtual async Task UpdateAsync(TEntity entity)
    {
        _context.Set<TEntity>().Update(entity);
        await _context.SaveChangesAsync();
    }

    public virtual async Task DeleteAsync(TEntity entity)
    {
        _context.Set<TEntity>().Remove(entity);
        await _context.SaveChangesAsync();
    }
    
    public virtual async Task DeleteAllAsync()
    {
        await _context.Set<TEntity>().ExecuteDeleteAsync();
    }
}