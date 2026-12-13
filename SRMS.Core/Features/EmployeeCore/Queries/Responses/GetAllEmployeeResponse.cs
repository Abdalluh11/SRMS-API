using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRMS.Core.Features.EmployeeCore.Queries.Responses
{
    public class GetAllEmployeeResponse
    {
        public int? UserId { get; set; } 
        public string? UserName { get; set; }
        public string? Email { get; set; }
        //public string? SystemUser { get; set; }
        public bool? IsActive { get; set; }
        // 2. Role
        public string? RoleName { get; set; }

        // 3. Party
        public string? FirstName { get; set; }
        public string? MiddleName { get; set; }
        public string? LastName { get; set; }
        //public string? PartyType { get; set; }

        // 4. PartiesPhone
        public string? PhoneNumber { get; set; }
        public string? Phones { get; set; }

        //// 5. PartiesAddress
        //public string? City { get; set; }
        //public string? Street { get; set; }
        //public string? ApartmentNumber { get; set; }

       public string? Addresses { get; set; }
        // 6. Employee
        public decimal? Salary { get; set; }
        public DateTime HireDate { get; set; }
        public string? ImageUrl { get; set; }
        public string? JobName { get; set; }
        public string? DepartmentName { get; set; }
        public int? AccountId { get; set; }
        public int? DepartmentId { get; set; }

        // 7. Cashier
        public bool? LocalFlag { get; set; }
        public bool? TakeAwayFlag { get; set; }

        // 8. DeliveryPerson
        public string? VehicleDetails { get; set; }
        public string? LicnseNumber { get; set; }
        public bool? DeliveryTakeaway_Flag { get; set; }
        public bool? Waiter_Flag { get; set; }
        public string? DeliveryStatus { get; set; }
    }
}
