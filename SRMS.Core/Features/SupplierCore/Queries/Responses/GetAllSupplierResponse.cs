using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRMS.Core.Features.SupplierCore.Queries.Responses
{
    public class GetAllSupplierResponse
    {

        public int? UserId { get; set; }
        public string? UserName { get; set; }
        public string? Email { get; set; }
        public string? PhoneNumber { get; set; }
        public string? SystemUser { get; set; }
        public bool? IsActive { get; set; }
        public string? RoleName { get; set; }
        public int? PartyId { get; set; }
        public string? PartyType { get; set; }
        public string? FirstName { get; set; }
        public string? MiddleName { get; set; }
        public string? LastName { get; set; }
        public string? FullName { get; set; }
        public int? SupplierId { get; set; }
        public int? SupplierAccountId { get; set; }
        public string? Phones { get; set; }
        public string? Addresses { get; set; }

    }
}
