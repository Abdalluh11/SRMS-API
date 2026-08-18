using SRMS.Data.DTOs;
using SRMS.Data.Entities;
using SRMS.Data.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRMS.Service.Abstracts
{
    public interface IPaymentMethodService
    {
            
            public Task<List<PaymentMethod>> GetPaymentMethodListAsync();
            public Task<PaymentMethod> GetPaymentMethodByIDAsync(int id);
            public Task<string> AddAsync(PaymentMethod paymentMethodDto);
            public Task<bool> IsNameExits(string name);
            //public Task<bool> IsNameArExistExcludeSelf(string nameAr, int id);
            public Task<string> EditAsync(PaymentMethodDto paymentMethod);
            public Task<string> DeleteAsync(PaymentMethodDto paymentMethod);

        //public IQueryable<PaymentMethod> FilterPaymentPaginatedQuerable(PaymentMethodOrderingEnum orderingEnum, string search);






    }
}
