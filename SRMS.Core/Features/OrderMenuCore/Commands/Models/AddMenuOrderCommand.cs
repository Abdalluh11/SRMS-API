
using MediatR;
using SRMS.Core.Bases;
using SRMS.Data.DTOs;
using SRMS.Data.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRMS.Core.Features.OrderMenuCore.Commands.Models
{
    public class AddMenuOrderCommand :IRequest<Response<string>>
    {
        public List<ProductMenuOrderDto> orderItems = null!;
    }
}
