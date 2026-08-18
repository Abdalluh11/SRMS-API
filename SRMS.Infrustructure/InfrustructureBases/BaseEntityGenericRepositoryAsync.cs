using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using SRMS.Data.Commons;
using SRMS.Infrustructure.Context;

namespace SRMS.Infrustructure.InfrustructureBases
{
    public class BaseEntityGenericRepositoryAsync<T> : IBaseEntityGenericRepositoryAsync<T> where T : BaseEntity
    {
        protected readonly SRMSDbContext _dbContext;
        protected readonly DbSet<T> _dbSet;

        public BaseEntityGenericRepositoryAsync(SRMSDbContext context)
        {
            _dbContext = context;
            _dbSet = context.Set<T>();
        }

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

        // ----------------------------------------------------------------------
        // عمليات الاستعلام - لا تحتاج لتعديل (بافتراض تطبيق Global Query Filter)
        // ----------------------------------------------------------------------

        public virtual IQueryable<T> GetTableAsTracking()
        {
            return _dbContext.Set<T>().AsQueryable();
        }

        public async Task<T?> GetByIdAsync(int id)
        {
            if (id <= 0)
                return default;

            return await _dbSet.FirstOrDefaultAsync(e => e.Id == id);
        }

        public async Task SaveChangeAsync()
        {
            await _dbContext.SaveChangesAsync();
        }

        public IQueryable<T> GetTableNoTracking()
        {
            // سيتم تطبيق فلتر IsDeleted = false تلقائياً هنا
            return _dbContext.Set<T>().AsNoTracking().AsQueryable();
        }

        public async Task<T> AddAsync(T entity , string userId = "1")
        {
            entity.CreatedAt = DateTime.UtcNow;
            entity.CreatedBy = userId;
            entity.IsDeleted = false;
            try
            {
                var result = await _dbContext.Set<T>().AddAsync(entity);
                await _dbContext.SaveChangesAsync();
             
               
                return result.Entity;
            }
            catch(Exception ex)
            {
                //throw new Exception("Database Error: " + ex.Message, ex);
                Console.WriteLine(ex.ToString());
                Console.WriteLine("Inner Exception: " + ex.InnerException?.Message);
                Console.WriteLine("Inner Inner Exception: " +
                                  ex.InnerException?.InnerException?.Message);

                throw;
            }
        }

        public async Task addRangeAsync(ICollection<T> entities)
        {
            await _dbContext.Set<T>().AddRangeAsync(entities);
            await _dbContext.SaveChangesAsync();
        }

        public async Task UpdateAsync(T entity)
        {
            _dbContext.Set<T>().Update(entity);
            await _dbContext.SaveChangesAsync();
        }

        public async Task<bool> ExistsIdAsync(int id)
        {
            if (id <= 0)
                return false;

            // سيتم تطبيق فلتر IsDeleted = false تلقائياً (Global Query Filter)
            return await _dbContext.Set<T>()
                                   .AsNoTracking()
                                   .AnyAsync(e => e.Id == id);
        }

        public async Task UpdateRangeAsync(ICollection<T> entities)
        {
            _dbContext.Set<T>().UpdateRange(entities);
            await _dbContext.SaveChangesAsync();
        }


        ///// <summary>
        ///// يقوم بتطبيق الحذف المنطقي (Soft Delete) عن طريق تحديث حقل IsDeleted.
        ///// </summary>
        ///
        public async Task DeleteAsync(T entity, string deletedBy = "System")
        {
            // التحقق من أن الكيان يدعم الحذف المنطقي (وهو مضمون بفضل القيد where T : BaseEntity)
            if (entity is BaseEntity softDeleteEntity)
            {
                softDeleteEntity.IsDeleted = true;
                softDeleteEntity.DeletedAt = DateTime.UtcNow;
                softDeleteEntity.DeletedBy = deletedBy;

                // نستخدم Update بدلاً من Remove
                _dbContext.Set<T>().Update(entity);
            }
            else
            {
                // في حال لم يكن الكيان يرث من BaseEntity (كإجراء احتياطي)
                _dbContext.Set<T>().Remove(entity);
            }

            await _dbContext.SaveChangesAsync();
        }


        ///// <summary>
        ///// يقوم بتطبيق الحذف المنطقي لمجموعة من الكيانات.
        ///// </summary>
        ///



        public async Task DeleteRangeAsync(ICollection<T> entities, string deletedBy = "System")
        {
            foreach (var entity in entities)
            {
                if (entity is BaseEntity softDeleteEntity)
                {
                    softDeleteEntity.IsDeleted = true;
                    softDeleteEntity.DeletedAt = DateTime.UtcNow;
                    softDeleteEntity.DeletedBy = deletedBy;

                    // لا نحتاج لتعيين State = Modified، لأننا سنستخدم UpdateRange
                }

                else
                {
                    // في حال لم يكن الكيان يرث من BaseEntity (كإجراء احتياطي)
                    _dbContext.Entry(entity).State = EntityState.Deleted;
                }
            }

            // نستخدم UpdateRange بدلاً من RemoveRange
            _dbContext.Set<T>().UpdateRange(entities);

            await _dbContext.SaveChangesAsync();
        }


        public virtual async Task<bool> DeleteByIdAsync(int id, string deletedBy = "System")
        {
            if (id <= 0)
                return false;

            var entity = await _dbSet.FirstOrDefaultAsync(e => e.Id == id);

            if (entity == null)
                return false;

            // Soft Delete (موروث من BaseEntity)
            entity.IsDeleted = true;
            entity.DeletedAt = DateTime.UtcNow;
            entity.DeletedBy = deletedBy;

            _dbSet.Update(entity);
            await _dbContext.SaveChangesAsync();

            return true;
        }

        public Task<List<T>> GetListAsync()
        {
            return _dbSet.ToListAsync();
        }

      
    }



}
