using SRMS.Core.Features.BankCore.Queries.Results;
using SRMS.Data.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRMS.Core.Mapping.BankMapping
{
    public partial class BankProfile
    {
        public void GetBankByIdQueryMapping()
        {
            CreateMap<BankDto, GetBankByIdResponse>();
        }

    }
    

}
