using Blocks.Domain;
using Blocks.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Blocks.EntityFramework
{

    public interface IRepository<TEntity> where TEntity : class, IEntity
    {
        TEntity FindByIdAsync(int id);
        Task<TEntity> GetByIdAsync(int id);
        Task<TEntity> AddAsync(TEntity entity);
        Task<TEntity> Update(TEntity entity);
        Task Remove(TEntity entity);
        Task<bool> DeleteByIdAsync(int id);
        Task<List<TEntity>> GetAllAsync();
        Task<int> SaveChangesAsync(CancellationToken ct = default);
    }

    public class Repository<TContext, TEntity> 
        where TContext : DbContext 
        where TEntity : class, IEntity
    {

        protected readonly TContext _dbContext;
        protected readonly DbSet<TEntity> _entity;

        public Repository(TContext dbContext)
        {
            _dbContext = dbContext;
            _entity = _dbContext.Set<TEntity>();
        }

        public TContext Context => _dbContext;
        public virtual DbSet<TEntity> Entity => _entity;

        protected virtual IQueryable<TEntity> Query() => _entity;

        public virtual async Task<TEntity?> FindByIdAsync(int id)
            => await _entity.FindAsync(id);

        public virtual async Task<TEntity> GetByIdAsync(int id)
            => await Query().SingleOrDefaultAsync(e => e.Id == id);

        public virtual async Task<TEntity> AddAsync(TEntity entity)
            => (await _entity.AddAsync(entity)).Entity;

        public virtual async Task<TEntity> Update(TEntity entity)
            => _entity.Update(entity).Entity;

        public virtual async Task Remove(TEntity entity)
            => _entity.Remove(entity);

        public virtual async Task<bool> DeleteByIdAsync(int id)
        {
            var rowsAffected = await _dbContext.Database.ExecuteSqlInterpolatedAsync($"DELETE FROM {typeof(TEntity).Name} WHERE Id = {id}");
            return rowsAffected > 0;
        }

        public virtual async Task<List<TEntity>> GetAllAsync() => await Query().ToListAsync();

        public async Task<int> SaveChangesAsync(CancellationToken ct = default)
            => await _dbContext.SaveChangesAsync(ct);

    }
}