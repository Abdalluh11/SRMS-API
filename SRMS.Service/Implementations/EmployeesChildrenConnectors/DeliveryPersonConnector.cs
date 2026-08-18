using SRMS.Data.DTOs;
using SRMS.Data.Entities;
using SRMS.Data.Entities.Identity;
using SRMS.Infrustructure.Abstracts;  // تم تصحيح الإملاء
using SRMS.Infrustructure.Repositories;
using SRMS.Service.Abstracts;
using SRMS.Service.Implementations.EmployeesChildrenConnectors;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRMS.Service.Implementations
{

//{
//  "userName": "DeliveryPerson1",
//  "email": "DeliveryPerson1@gmail.com",
//  "password": "DeliveryPerson1@",
//  "confirmPassword": "DeliveryPerson1@",
//  "userType": "Party",
//  "roleName": "Delivery Person",
//  "partyTypePos": "Employee",
//  "firstName":"PartyType4" ,
//  "middleName": "Employee4",
//  "lastName":"DeliveryPerson1",
//  "phone": "Prty4Emp4Delivery1",
//  "city": "Prty4Emp4Delivery1",
//  "street": "Prty4Emp4Delivery1",
//  "apartmentNumber": "Prty4Emp4Delivery1",
//  "salary": 500,
//  "jobName": "DeliveryPerson",
//  "departmentId": 1002,
// "deliveryTakeaway_Flag": true,
//  "waiter_Flag": false,
// "vehicleDetails": "DeliveryPerson1Details",
//  "licnseNumber": "DeliveryPersonLicnseNumber"
   
//}



public class DeliveryPersonConnector(IDeliveryPersonRepository deliveryPersonRepository) : IUserConnector
    {
        private readonly IDeliveryPersonRepository _deliveryPersonRepository = deliveryPersonRepository;

        public async Task<string> AddAsync(UserDTOs user, int userId)
        {
            DeliveryPerson deliveryPerson = new DeliveryPerson();
            deliveryPerson.Id = userId;
            deliveryPerson.Status = "available";

     
            if (user.DeliveryTakeaway_Flag == null || user.Waiter_Flag == null)
            {
                return "Failed";  
            }

            deliveryPerson.DeliveryTakeaway_Flag = (bool)user.DeliveryTakeaway_Flag;
            deliveryPerson.Waiter_Flag = (bool)user.Waiter_Flag;

            // Vehicle Details
            deliveryPerson.VehicleDetails = user.VehicleDetails ?? " ";

            // License Number
            deliveryPerson.LicnseNumber = user.LicnseNumber ?? " ";  

            // Add Delivery Person
            var resultDeliveryPerson = await _deliveryPersonRepository.AddAsync(deliveryPerson);
            if (resultDeliveryPerson != null)
            {
                return "Success"; 
            }

            return "Failed";  
        }

        public async Task<string> DeleteAsync(int userId)
        {
            var deliveryPerson = await _deliveryPersonRepository.GetDeliveryPersonByUserId(userId);
            if (deliveryPerson != null)
            {
                var resultDelivery = await _deliveryPersonRepository.GetByIdAsync(deliveryPerson.Id);
                if (resultDelivery != null) return "Success";
                return "Failed";
            }
            return "Failed";
        }

        public Task<string> EditAsync(UserDTOs user)
        {
            throw new NotImplementedException();
        }

        public async Task<string> EditAsync(UserDTOs oldUser, UserDTOs newUser)
        {
            var existDelivery = await _deliveryPersonRepository.GetDeliveryPersonByUserId((int)newUser.id!);
            if (existDelivery == null) return "Failed";

            existDelivery.Status = newUser.Status ?? existDelivery.Status;

            existDelivery.DeliveryTakeaway_Flag = newUser.DeliveryTakeaway_Flag ?? existDelivery.DeliveryTakeaway_Flag;
            existDelivery.Waiter_Flag = newUser.Waiter_Flag ?? existDelivery.Waiter_Flag;
            existDelivery.VehicleDetails = newUser.VehicleDetails ?? existDelivery.VehicleDetails;
            existDelivery.LicnseNumber = newUser.LicnseNumber ?? existDelivery.VehicleDetails;

            var result = _deliveryPersonRepository.UpdateAsync(existDelivery);
            if (result == null) return "Failed";
            return "Success";
        }


        public async Task<UserDTOs> GetByIdAsync(int id)
        {
            UserDTOs user = new UserDTOs();
            var delivery = await _deliveryPersonRepository.GetDeliveryPersonByUserId(id);
            user.id = delivery!.Id;
            user.DeliveryTakeaway_Flag = delivery.DeliveryTakeaway_Flag;
            user.Waiter_Flag = delivery.Waiter_Flag;
            user.LicnseNumber = delivery.LicnseNumber;
            user.VehicleDetails = delivery.VehicleDetails;
            return user;
        }

        public Task<List<UserDTOs>> GetListAsync(string type)
        {
            throw new NotImplementedException();
        }
    }
}