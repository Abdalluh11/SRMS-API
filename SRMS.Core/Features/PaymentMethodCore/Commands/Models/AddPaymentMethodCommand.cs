using MediatR;
using Microsoft.Identity.Client;
using SRMS.Core.Bases;
//using SRMS.Core.Features.SessionTable.Command.Results;
using SRMS.Data.Entities;
using SRMS.Data.Results;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRMS.Core.Features.PaymentMethodCore.Commands.Models
{
    public class AddPaymentMethodCommand : IRequest<Response<string>>
    {
  
            public string Name { get; set; } = string.Empty;
            public string? ImageUrl { get; set; }
   

}
}
