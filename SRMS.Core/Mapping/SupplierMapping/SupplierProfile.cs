using AutoMapper;
using SRMS.Core.Features.SupplierCore.Queries.Responses;
using SRMS.Data.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRMS.Core.Mapping.SupplierMapping
{
    public partial class SupplierProfile: Profile
    {
        public SupplierProfile() {
            CreateMap<UserRespone, GetAllSupplierResponse>();
        }
    }
}
