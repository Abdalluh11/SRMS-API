using Microsoft.EntityFrameworkCore;
using SRMS.Data.DTOs;
using SRMS.Data.Entities;
using SRMS.Data.Enums;
using SRMS.Infrustructure.Abstracts;
using SRMS.Infrustructure.Repositories;
using SRMS.Service.Abstracts;
namespace SRMS.Service.Implementations
{
    public class PaymentMethodService : IPaymentMethodService
    {
        #region Fields
        private readonly IPaymentMethodRepository _paymentMethodRepository;

        #endregion

        #region Constructor
        public PaymentMethodService(IPaymentMethodRepository paymentMethodRepository)
        {
            _paymentMethodRepository = paymentMethodRepository;
        }


        #endregion

        #region Handle Functions
        public async Task<List<PaymentMethod>> GetPaymentMethodListAsync()
        {
            return await _paymentMethodRepository.GetListAsync();
        }

        public IPaymentMethodRepository Get_paymentMethodRepository()
        {
            return _paymentMethodRepository;
        }

        public async Task<PaymentMethod> GetPaymentMethodByIDAsync(int id)
        {
            var paymentMethod = _paymentMethodRepository.GetTableNoTracking().Where(x => x.Id.Equals(id)).FirstOrDefaultAsync();
            return await paymentMethod ?? new PaymentMethod();
        }

        public async Task<string> AddAsync(PaymentMethod paymentMethod)
        {
            // Added Payment Method
            await _paymentMethodRepository.AddAsync(paymentMethod);
            return "Sucess";
        }

        public async Task<bool> IsNameExits(string name)
        {
            // check if the name Exist or not
            var paymentMethodResult = await _paymentMethodRepository.GetTableNoTracking().Where(x => x.Name.Equals(name)).FirstOrDefaultAsync();
            if (paymentMethodResult == null) return false;
            return true;
        }

        public async Task<bool> IsNameArExistExcludeSelf(string nameAr, int id)
        {
            //Check if the name is Exist Or not
            var paymentMethod = await _paymentMethodRepository.GetTableNoTracking().Where(x => x.Name.Equals(nameAr) & !x.Id.Equals(id)).FirstOrDefaultAsync();
            if (paymentMethod == null) return false;
            return true;
        }

        public async Task<string> EditAsync(PaymentMethod paymentMethod)
        {
            await _paymentMethodRepository.UpdateAsync(paymentMethod);
            return "Success";
        }

        public async Task<string> DeleteAsync(PaymentMethod paymentMethod)
        {
            var trans = _paymentMethodRepository.BeginTransaction();
            try
            {
                await _paymentMethodRepository.DeleteAsync(paymentMethod);
                await trans.CommitAsync();
                return "Success";
            }
            catch (Exception)
            {
                await trans.RollbackAsync();

                return "Falied";
            }
        }

        public Task<string> EditAsync(PaymentMethodDto paymentMethod)
        {
            throw new NotImplementedException();
        }

        public Task<string> DeleteAsync(PaymentMethodDto paymentMethod)
        {
            throw new NotImplementedException();
        }

        //public IQueryable<PaymentMethod> FilterAccountPaginatedQuerable(AccountOrderingEnum orderingEnum, string search)
        //{

        //    var querable = _paymentMethodRepository.GetTableNoTracking().AsQueryable();
        //    if (search != null)
        //    {

        //        querable = querable.Where(x => x.Name.Contains(search) || x.Type.Contains(search));
        //    }

        //    switch (orderingEnum)
        //    {
        //        case AccountOrderingEnum.Id:
        //            querable = querable.OrderBy(x => x.Id);
        //            break;

        //        case AccountOrderingEnum.CreatedAt:
        //            querable = querable.OrderBy(x => x.CreatedAt);
        //            break;

        //    }

        //    return querable;
        //}







        #endregion
    }
}
