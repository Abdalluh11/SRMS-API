using MediatR;
using SRMS.Core.Bases;
using SRMS.Data.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRMS.Core.Features.BankCore.Commands.Models
{
    public class AddBankCommand : BankDto, IRequest<Response<string>>
    {
       
    }
}
