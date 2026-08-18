//using Microsoft.EntityFrameworkCore;
//using SRMS.Data.Entities;
//using SRMS.Infrustructure.Abstracts;
//using SRMS.Service.Abstracts;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace SRMS.Service.Implementations
//{
//    public class SubInventoryService(ISubInventoryRepository subInventoryRepository ,
//                                        IAccountService accountService) : ISubInventoryService
//    {
//        #region Fields
//        private readonly ISubInventoryRepository _subInventoryRepository = subInventoryRepository;
//        private readonly IAccountService _accountService = accountService;

//        #endregion


//        #region Handle Functions
//        public async Task<List<SubInventory>> GetSubInventoryListAsync()
//        {
//            return await _subInventoryRepository.GetListAsync();
//        }

//        public async Task<SubInventory> GetSubInventoryByIDAsync(int id)
//        {
//            var subinventory = await _subInventoryRepository.GetTableNoTracking().Where(x => x.Id.Equals(id)).FirstOrDefaultAsync();
//            return  subinventory ?? new SubInventory();
//        }

//        //public async Task<SubInventory> AddAsync(SubInventory subInventory)
//        //{
//        //    // Added 
//        //    await _subInventoryRepository.AddAsync(subInventory);
//        //    return "Sucess";
//        //}

//        public Task<SubInventory> AddAsync(Account account)
//        {
//            throw new NotImplementedException();
//        }











//        #endregion

//    }
//}