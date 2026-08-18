using SRMS.Data.DTOs;
using SRMS.Data.Entities;
using SRMS.Data.Entities.Identity;
using SRMS.Data.Interfaces;
using SRMS.Infrustructure.Abstracts; 
using SRMS.Infrustructure.Repositories;
using SRMS.Service.Abstracts;
using SRMS.Service.Implementations.PartyConnectors;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRMS.Service.Implementations
{
    /*
   {
  "userName": "Customer1",
  "email": "Customer1@gmail.com",
  "password": "Customer1@",
  "confirmPassword": "Customer1@",
  "userType": "Party",
  "roleName": "Customer",
  "partyTypePos": "Customer",
  "firstName":"PartyType",
  "middleName": "Customer",
  "lastName":"Customer1",
  "phone": "Customer1",
  "city": "Customer1",
  "street": "Customer1",
  "apartmentNumber": "Customer1"
  
  
}

  

     */
    public class CustomerConnector(IFeedbackSourceRepository feedbackSourceRepository,
                                   ICustomerRepository customerRepository) : IUserConnector
    {
        private readonly IFeedbackSourceRepository _feedbackSourceRepository = feedbackSourceRepository;
        private readonly ICustomerRepository _customerRepository = customerRepository;

        public async Task<string> AddAsync(UserDTOs user, int userId)
        {
            Customer customer = new Customer();
            customer.Id = userId;

            // Create the feedback source
            FeedbackSource feedbackSource = new FeedbackSource();
            var result = await _feedbackSourceRepository.AddAsync(feedbackSource);  

            if (result != null)
            {
                customer.FeedbackSourceId = feedbackSource.Id;
            }
            // تم إزالة التكرار: customer.FeedbackSourceId = feedbackSource.Id; (كان مكررًا)

            var resultCustomer = await _customerRepository.AddAsync(customer);  

            if (resultCustomer != null)
            {
                return "Success";  
            }

            return "Failed";  
        }

        public async Task<string> DeleteAsync(int userId)
        {
            var customer = await _customerRepository.GetCustomerByUserId(userId);

            if (customer == null) return "Failed";
            var trans = _customerRepository.BeginTransaction();
            try
            {
                await _customerRepository.DeleteByIdAsync(customer!.Id);
                await trans.CommitAsync();
                return "Success";
            }
            catch (Exception)
            {
                await trans.RollbackAsync();
                return "Failed";
            }
        }



        public async Task<string> EditAsync(UserDTOs oldUser, UserDTOs newUser)
        {
            var customer = await _customerRepository.GetCustomerByUserId((int)oldUser.id!);
            
            if (customer == null) return "Failed";
            return "Success";
        }


        public async Task<UserDTOs> GetByIdAsync(int id)
        {
            UserDTOs user = new UserDTOs();
            var customer = await _customerRepository.GetCustomerByUserId(id);
            user.id = customer!.Id;
            user.FeedbackSourceId = customer!.FeedbackSourceId;
            return user;
        }

        public Task<List<UserDTOs>> GetListAsync(string type)
        {
            throw new NotImplementedException();
        }
    }
}