using SRMS.Data.DTOs;
using SRMS.Service.Implementations.PartyConnectors;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRMS.Service.Implementations.EmployeesChildrenConnectors
{
    public interface IEmployeeConnector : IPartyConnector
    {
        new Task<string> AddAsync(UserDTOs user, int userId);
    }
}
