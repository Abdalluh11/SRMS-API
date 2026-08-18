using SRMS.Data.DTOs;
using SRMS.Service.Abstracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRMS.Service.Implementations.PartyConnectors
{
    public interface IPartyConnector: IUserConnector
    {
        new Task<string> AddAsync(UserDTOs user, int userId);
    }
}
