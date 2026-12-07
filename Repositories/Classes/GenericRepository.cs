using Microsoft.EntityFrameworkCore;
using MVC02.Contexts;
using MVC02.Entities;
using MVC02.Repositories.Interfaces;
using System.Linq.Expressions;

namespace MVC02.Repositories.Classes
{
    public class GenericRepository<TEntity>:IGenericRepository<TEntity> where TEntity :BaseEntity
    {
        protected readonly GymDbContext _dbContext;
        protected readonly DbSet<TEntity> _Set;

        public GenericRepository(GymDbContext dbContext)
        {
            _dbContext = dbContext;
            _Set= dbContext.Set<TEntity>();
        }

        public async Task<int> AddAsync(TEntity entity, CancellationToken ct = default)
        {
            _Set.Add(entity);
            return await SaveAsync(ct);
        }

        public Task<bool> AnyAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken ct = default)
            => _Set.AnyAsync(predicate, ct);

        public async Task<int> DeleteAsync(TEntity entity, CancellationToken ct = default)
        {
            _Set.Remove(entity);
            return await SaveAsync(ct);
        }

        public async Task<TEntity?> FirstOrDefaultAsync(Expression<Func<TEntity, bool>> predicate, bool tracking = false, CancellationToken ct = default)
        {
            IQueryable<TEntity> query = tracking ? _Set : _Set.AsNoTracking();
            return await query.FirstOrDefaultAsync(predicate, ct);
        }

        public async Task<IEnumerable<TEntity>> GetAllAsync(CancellationToken ct = default)
        {
            IQueryable<TEntity> query = _Set.AsNoTracking();
            return await query.ToListAsync(ct);
        }

        public Task<TEntity?> GetByIdAsync(int id, CancellationToken ct = default)
        => _Set.FindAsync([id], ct).AsTask();

        public async Task<int> UpdateAsync(CancellationToken ct = default)
        {
            return await SaveAsync(ct);
        }
        

        #region Helper Method
        private async Task<int> SaveAsync(CancellationToken ct)
        {
            try
            {
                return await _dbContext.SaveChangesAsync(ct);
            }
            catch (DbUpdateException ex)
            {
                return 0;
            }
        }
        #endregion
    }
}
