using SRMS.Data.DTOs;
using SRMS.Data.Entities;
using SRMS.Service.Abstracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRMS.Service.Implementations.PartyConnectors
{

    /*

    {
  "userName": "OtherParty1",
  "email": "OtherParty1@gmail.com",
  "password": "OtherParty1@",
  "confirmPassword": "OtherParty1@",
  "userType": "Party",
  "roleName": "Other Party",
  "partyTypePos": "OtherParty",
  "firstName":"PartyType",
  "middleName": "OtherParty",
  "lastName":"OtherParty1",
  "phone": "OtherParty1",
  "city": "OtherParty1",
  "street": "OtherParty1",
  "apartmentNumber": "OtherParty1"
}

    */

public class OtherPartyConnector : IUserConnector
    {
        public OtherPartyConnector() { }
        public async Task<string> AddAsync(UserDTOs user, int userId)
        {
            return "Success";
        }

        public async Task<string> EditAsync(UserDTOs user)
        {
            // if supplier is found and user is supplier
            if (user.PartyTypePos == "OtherParty") return "Success";
            return "Success";
        }
        public async Task<string> DeleteAsync(int userId)
        {
            return "Success";
        }

       

        public Task<List<UserDTOs>> GetListAsync(string type)
        {
            throw new NotImplementedException();
        }

        public async Task<string> EditAsync(UserDTOs oldUser, UserDTOs newUser)
        {
            return "Success";
        }

        public async Task<UserDTOs> GetByIdAsync(int id)
        {
            UserDTOs user = new UserDTOs();
            user.id = id;
            return user;
        }
    }
}
