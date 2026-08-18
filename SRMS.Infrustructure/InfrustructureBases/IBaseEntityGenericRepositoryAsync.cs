using Microsoft.EntityFrameworkCore.Storage;
using SRMS.Data.Commons;

namespace SRMS.Infrustructure.InfrustructureBases
{
    public interface IBaseEntityGenericRepositoryAsync<T> where T : BaseEntity
    {

        public Task<T?> GetByIdAsync(int id);
        public Task SaveChangeAsync();
        public IDbContextTransaction BeginTransaction();
        public void Commit();
        public void RollBack();
        public IQueryable<T> GetTableNoTracking();
        //IQueryable<T> GetTableAsTracking();
        public Task<T> AddAsync(T entity, string userId = "1");
        public Task addRangeAsync(ICollection<T> entities);
        public Task UpdateAsync(T entity);
        public Task<bool> ExistsIdAsync(int id);
        public Task UpdateRangeAsync(ICollection<T> entities);
        public Task DeleteAsync(T entity, string deletedBy = "System");
        /// <summary>
        /// يقوم بالحذف المنطقي (Soft Delete) عن طريق تعيين IsDeleted = true.
        /// </summary>
        public Task DeleteRangeAsync(ICollection<T> entities, string deletedBy = "System");


        public Task<List<T>> GetListAsync();

        public Task<bool> DeleteByIdAsync(int id, string deleteBy = "System");



    }
}
