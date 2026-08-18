using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRMS.Core.Mapping.BankMapping
{
    public partial class BankProfile: Profile
    {
        public BankProfile()
        {
            GetAllBankQueryMapping();
            GetBankByIdQueryMapping();
            GetBankPaginationMapping();
        }
    }
}
