using Microsoft.EntityFrameworkCore;
using SRMS.Data.Entities;
using SRMS.Data.Requests;
using SRMS.Infrustructure.Abstracts;
using SRMS.Service.Abstracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRMS.Service.Implementations
{
    public class UnitOfMeasureService(IUnitOfMeasureRepository unitOfMeasureRepository) : IUnitOfMeasureService
    {
        #region fields

        private readonly IUnitOfMeasureRepository _unitOfMeasureRepository = unitOfMeasureRepository;

        public async Task<string> AddAsync(UnitOfMeasure U_O_M)
        {
            var result = await _unitOfMeasureRepository.AddAsync(U_O_M);
            if (result != null)
                return "Success";
            return "Failed";
        }

        public async Task<string> DeleteAsync(UnitOfMeasure U_O_M)
        {
            var trans = _unitOfMeasureRepository.BeginTransaction();
            try
            {
                await _unitOfMeasureRepository.DeleteAsync(U_O_M);
                await trans.CommitAsync();
                return "Success";
            }
            catch (Exception)
            {
                await trans.RollbackAsync();

                return "Falied";
            }
        }

        public async Task<string> DeleteByIdAsync(int id)
        {
            var result = await _unitOfMeasureRepository.DeleteByIdAsync(id);

            if (result)
                return "Success";
            return "Failed";
        }

        public async Task<string> DeleteByNameAsync(string name)
        {
            var entity = await this.GetUOM_ByNameAsync(name);
            if (entity == null) return "Falied";

            var trans = _unitOfMeasureRepository.BeginTransaction();
            try
            {
                await _unitOfMeasureRepository.DeleteAsync(entity);
                await trans.CommitAsync();
                return "Success";
            }
            catch (Exception)
            {
                await trans.RollbackAsync();

                return "Falied";
            }
        }

        public async Task<string> EditAsync(UnitOfMeasure U_O_M)
        {
            await _unitOfMeasureRepository.UpdateAsync(U_O_M);
            return "Success";
        }

        public async Task<bool> ExistsByIdAsync(int id)
        {
            return await _unitOfMeasureRepository.ExistsIdAsync(id);
        }

        public async Task<List<UnitOfMeasure>> GetUOMListAsync()
        {
            return await _unitOfMeasureRepository.GetListAsync();
        }
        public async Task<UnitOfMeasure?> GetUOM_ByIdAsync(int id)
        {
            var UnitOM = _unitOfMeasureRepository.GetTableNoTracking().Where(x => x.Id.Equals(id)).FirstOrDefault();

            return await Task.FromResult(UnitOM);
        }
        public async Task<UnitOfMeasure?> GetUOM_ByNameAsync(string name)
        {
            var UnitOM = _unitOfMeasureRepository.GetTableNoTracking().Where(x => x.Name.Equals(name)).FirstOrDefault();
            return await Task.FromResult(UnitOM);
        }

        public async Task<bool> IsNameExits(string name)
        {
            // check if the name Exist or not
            if (await _unitOfMeasureRepository.GetTableNoTracking().Where(x => x.Name.Equals(name)).FirstOrDefaultAsync() == null) return false;
            return true;
        }

        public IQueryable<UnitOfMeasure> GetUOMQueryable()
        {
            return _unitOfMeasureRepository.GetTableNoTracking();
        }

        public async Task<bool> IsSymbolExits(string symbol)
        {
            // check if the name Exist or not
            if (await _unitOfMeasureRepository.GetTableNoTracking().Where(x => x.symbol.Equals(symbol)).FirstOrDefaultAsync() == null) return false;
            return true;
        }





        #endregion



        #region Functions handles






        #endregion





    }


}

