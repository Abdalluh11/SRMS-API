
using MediatR;
using SRMS.Core.Bases;
using SRMS.Data.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRMS.Core.Features.ProductCore.Commands.Models
{
    public class AddProductCommand : IRequest<Response<string>>
    {
        public string? Description { get; set; }
        public string? Name { get; set; }
        public string ImageUrl { get; set; } = string.Empty;
        public int KitchenDepartmentId { get; set; }

    }
}
