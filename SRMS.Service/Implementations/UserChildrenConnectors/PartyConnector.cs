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
    public class PartyConnector(IFeedbackSourceRepository feedbackSourceRepository,
                                   ICustomerRepository customerRepository,
                                   IEmployeeRepository employeeRepository,
                                   IAccountRepository accountRepository,
                                   IAdminRepository adminRepository,
                                   IOtherEmployeeRepository otherEmployeeRepository,
                                   IProductionManagerRepository productionManagerRepository,
                                   IDeliveryPersonRepository deliveryPersonRepository,
                                   ICashierRepository cashierRepository,
                                   ISupplierRepository supplierRepository,
                                   IPartyRepository partyRepository,
                                   IPartiesPhoneRepository partiesPhoneRepository,
                                   IPartiesAddressRepository partiesAddressRepository,
                                   IInventoryManagerRepository inventoryManagerRepository) : IUserConnector
    {

        private readonly IFeedbackSourceRepository _feedbackSourceRepository = feedbackSourceRepository;
        private readonly ICustomerRepository _customerRepository = customerRepository;
        private readonly IPartiesPhoneRepository _partiesPhoneRepository = partiesPhoneRepository;
        private readonly IPartiesAddressRepository _partiesAddressRepository = partiesAddressRepository;
        private readonly IAccountRepository _accountRepository = accountRepository;
        private readonly IEmployeeRepository _employeeRepository = employeeRepository;
        private readonly IAdminRepository _adminRepository = adminRepository;
        private readonly ICashierRepository _cashierRepository = cashierRepository;
        private readonly IDeliveryPersonRepository _deliveryPersonRepository = deliveryPersonRepository;
        private readonly IOtherEmployeeRepository _otherEmployeeRepository = otherEmployeeRepository;
        private readonly IProductionManagerRepository _productionManagerRepository = productionManagerRepository;
        private readonly ISupplierRepository _supplierRepository = supplierRepository;
        private readonly IPartyRepository _partyRepository = partyRepository;
        private readonly IInventoryManagerRepository _inventoryManagerRepository = inventoryManagerRepository;
        public async Task<string> AddAsync(UserDTOs user, int userId)
        {
            if (user.UserType == "Party")
            {
                Party party = new Party();
                party.Id = userId;

                // PartyType
                if (user.PartyTypePos == null) return "Failed";
                party.PartyType = user.PartyTypePos;

                // FirstName
                if (user.FirstName == null) return "Failed";
                party.FirstName = user.FirstName;

                // MiddleName
                if (user.MiddleName == null) return "Failed";
                party.MiddleName = user.MiddleName;

                // LastName
                if (user.LastName == null) return "Failed";
                party.LastName = user.LastName;

                var resultParty = await _partyRepository.AddAsync(party);
                if (resultParty == null) return "Failed";

                // Phone party
                PartiesPhone phone = new PartiesPhone();
                phone.PartyId = userId;
                phone.Phone = user.Phone ?? " ";
                var resultPartyPhone = await _partiesPhoneRepository.AddAsync(phone);  
                if (resultPartyPhone == null) return "Failed";

                // Address
                PartiesAddress address = new PartiesAddress();
                address.PartyId = userId;
                address.City = user.City ?? " ";  
                address.Street = user.Street ?? " ";
                address.ApartmentNumber = user.ApartmentNumber ?? " ";
                var resultAddress = await _partiesAddressRepository.AddAsync(address);
                if (resultAddress == null) return "Failed";

                // Create children and check result
                IUserConnector entity = CreatePartyChildren(user.PartyTypePos);
                var childResult = await entity.AddAsync(user, userId); 
                return childResult == "Success" ? "Success" : "Failed";
            }

            return "Failed";
        }
        public IUserConnector CreatePartyChildren(string type)
        {
            if (type == null) throw new ArgumentException("Invalid PartyType");

            switch (type)
            {
                case "Customer":
                    return new CustomerConnector(_feedbackSourceRepository, _customerRepository);
                case "Supplier":
                    return new SupplierConnector(_accountRepository, _supplierRepository);
                case "Employee":
                    return new EmployeeConnector(_adminRepository,
                                                 _otherEmployeeRepository,
                                                 _productionManagerRepository,
                                                 _deliveryPersonRepository,
                                                 _cashierRepository,
                                                 _employeeRepository,
                                                 _accountRepository,
                                                 _inventoryManagerRepository);
                default:
                    return new OtherPartyConnector();
                    //throw new ArgumentException("Invalid UserType");
            }
        }

        public async Task<string> DeleteAsync(int userId)
        {
            var party = await _partyRepository.GetPartyByUserId(userId);

            if (party == null) return "Failed";

            // Supplier deletion is already inside ApplicationUserService's transaction.
            // Do not start a nested EF transaction for this child operation.
            if (string.Equals(party.PartyType, "Supplier", StringComparison.OrdinalIgnoreCase))
            {
                var supplierResult = await CreatePartyChildren(party.PartyType).DeleteAsync(party.Id);
                if (supplierResult != "Success") return "Failed";

                return await _partyRepository.DeleteByIdAsync(party.Id) ? "Success" : "Failed";
            }

            var trans = _partyRepository.BeginTransaction();
            try
            {
                // Create children and check result
                IUserConnector entity = CreatePartyChildren(party.PartyType);
                var childResult = await entity.DeleteAsync(party.Id);
                if(childResult != "Success") return "Failed";

                var partyResult = await _partyRepository.DeleteByIdAsync(party!.Id);
                if (!partyResult) return "Failed";

                await trans.CommitAsync();
                return "Success";
            }
            catch (Exception)
            {
                await trans.RollbackAsync();
                return "Falied";
            }
        }

        public Task<List<UserDTOs>> GetListAsync(string type)
        {
            throw new NotImplementedException();
        }

        public async Task<string> EditAsync(UserDTOs oldUser, UserDTOs newUser)
        {
            var party = await _partyRepository.GetPartyByUserId((int) oldUser.id!);
           
            if (party == null) return "Failed";
            
           
            party.FirstName = string.IsNullOrWhiteSpace(newUser.FirstName) ? party.FirstName : newUser.FirstName;
            party.MiddleName = string.IsNullOrWhiteSpace(newUser.MiddleName) ? party.MiddleName : newUser.MiddleName;
            party.LastName = string.IsNullOrWhiteSpace(newUser.LastName) ? party.LastName : newUser.LastName;


            if (!string.IsNullOrWhiteSpace(newUser.Phone))
            {
                var phone = await _partiesPhoneRepository.GetByPartyId(party.Id);
                if (phone == null)
                {
                    await _partiesPhoneRepository.AddAsync(new PartiesPhone
                    {
                        PartyId = party.Id,
                        Phone = newUser.Phone
                    });
                }
                else
                {
                    phone.Phone = newUser.Phone;
                    await _partiesPhoneRepository.UpdateAsync(phone);
                }
            }

            var hasAddressUpdate = !string.IsNullOrWhiteSpace(newUser.City)
                || !string.IsNullOrWhiteSpace(newUser.Street)
                || !string.IsNullOrWhiteSpace(newUser.ApartmentNumber);
            if (hasAddressUpdate)
            {
                var address = await _partiesAddressRepository.GetByPartyId(party.Id);
                if (address == null)
                {
                    await _partiesAddressRepository.AddAsync(new PartiesAddress
                    {
                        PartyId = party.Id,
                        City = newUser.City ?? string.Empty,
                        Street = newUser.Street ?? string.Empty,
                        ApartmentNumber = newUser.ApartmentNumber ?? string.Empty
                    });
                }
                else
                {
                    if (!string.IsNullOrWhiteSpace(newUser.City)) address.City = newUser.City;
                    if (!string.IsNullOrWhiteSpace(newUser.Street)) address.Street = newUser.Street;
                    if (!string.IsNullOrWhiteSpace(newUser.ApartmentNumber)) address.ApartmentNumber = newUser.ApartmentNumber;
                    await _partiesAddressRepository.UpdateAsync(address);
                }
            }

            IUserConnector entity = CreatePartyChildren(newUser.PartyTypePos!);

            if (newUser.PartyTypePos != party.PartyType)
            {
                // add new type 
                var newResult = await entity.AddAsync(newUser, (int)newUser!.id!);
                if (newResult == "Failed") return "Failed";

                // remove old type
                IUserConnector entityRemove = CreatePartyChildren(party.PartyType!);
                var removeResult = await entityRemove.DeleteAsync((int)newUser!.id!);
                if (removeResult == "Failed") return "Failed";
            }
            else
            {
                // if OldTypeParty = newTypeParty
                var createResult = await entity.EditAsync(oldUser, newUser);
                if (createResult == "Failed") return "Failed";
            }

            party.PartyType = newUser.PartyTypePos ?? party.PartyType;
            await _partyRepository.UpdateAsync(party);
            return "Success";
         
        }

        public async Task<UserDTOs> GetByIdAsync(int id)
        {
            var party = await _partyRepository.GetPartyByUserId(id);
            IUserConnector entity = CreatePartyChildren(party!.PartyType!);
            var user = await entity.GetByIdAsync(id);
            user.PartyTypePos = party.PartyType;
            user.FirstName = party.FirstName;
            user.MiddleName = party.MiddleName;
            user.LastName = party.LastName;

            // get the phone by partyId
            var phone = await _partiesPhoneRepository.GetByPartyId(party.Id);
            user.Phone = phone!.Phone!;

            // get the address by partyId
            var address = await _partiesAddressRepository.GetByPartyId(party.Id);
            user.ApartmentNumber = address!.ApartmentNumber;
            user.City = address.City;
            user.Street = address.Street;
            return user;
        }
    }
}
