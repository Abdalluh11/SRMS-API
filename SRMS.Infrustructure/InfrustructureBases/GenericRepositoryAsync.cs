using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using SRMS.Infrustructure.Context;

namespace SRMS.Infrustructure.InfrustructureBases
{
    public class GenericRepositoryAsync<T>(SRMSDbContext dbContext) : IGenericRepositoryAsync<T> where T : class
    {
        protected readonly SRMSDbContext _dbContext = dbContext;

        public IDbContextTransaction BeginTransaction()
        {
            return _dbContext.Database.BeginTransaction();
        }


        public void Commit()
        {
            _dbContext.Database.CommitTransaction();
        }



        public void RollBack()
        {
            _dbContext.Database.RollbackTransaction();
        }

        public virtual IQueryable<T> GetTableAsTracking()
        {
            return _dbContext.Set<T>().AsQueryable();
        }



        public virtual async Task<T?> GetByIdAsync(int id)
        {
            if (id <= 0) return default;

            return await _dbContext.Set<T>().FindAsync(id);
        }

        public IQueryable<T> GetTableNoTracking()
        {
            return _dbContext.Set<T>().AsNoTracking().AsQueryable();
        }

        public virtual async Task addRangeAsync(ICollection<T> entities)
        {
            await _dbContext.Set<T>().AddRangeAsync(entities);
            await _dbContext.SaveChangesAsync();
        }

        public virtual async Task<T> AddAsync(T entity)
        {
            await _dbContext.Set<T>().AddAsync(entity);
            await _dbContext.SaveChangesAsync();

            return entity;
        }


        public virtual async Task UpdateAsync(T entity)
        {

            _dbContext.Set<T>().Update(entity);
            await _dbContext.SaveChangesAsync();
        }


        public virtual async Task DeleteAsync(T entity)
        {

            _dbContext.Set<T>().Remove(entity);

            await _dbContext.SaveChangesAsync();
        }

        public async Task DeleteRangeAsync(ICollection<T> entities)
        {
            foreach (var entity in entities)
            {
                _dbContext.Entry(entity).State = EntityState.Deleted;
            }

            await _dbContext.SaveChangesAsync();
        }

        public virtual async Task SaveChangeAsync()
        {
            await _dbContext.SaveChangesAsync();
        }


        public virtual async Task UpdateRangeAsync(ICollection<T> entities)
        {
            _dbContext.Set<T>().UpdateRange(entities);
            await _dbContext.SaveChangesAsync();
        }

        public Task<List<T>> GetListAsync()
        {
            return _dbContext.Set<T>().ToListAsync();
        }

    }
}
