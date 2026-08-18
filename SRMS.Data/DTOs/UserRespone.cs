using SRMS.Data.Commons;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRMS.Data.DTOs
{
    public class UserRespone : BaseEntity
    {
        public int? UserId { get; set; }
        public string UserName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string? PhoneNumber { get; set; }
        public bool IsActive { get; set; } = true;
        public string? RoleName { get; set; }
        public string? SystemUser { get; set; }
        public int? PartyId { get; set; }
        public string? PartyType { get; set; }
        public string? FirstName { get; set; }
        public string? MiddleName { get; set; }
        public string? LastName { get; set; }
        public string? FullName { get; set; }

        public int? EmployeeId { get; set; }
        public string? ImageUrl { get; set; }
        public decimal? Salary { get; set; }
        public string? JobName { get; set; }
        public DateTime? HireDate { get; set; }

        public int? AccountId { get; set; }
        public int? DepartmentId { get; set; }

        public string? DepartmentName { get; set; }
        public int? CustomerId { get; set; }
        public int? SupplierId { get; set; }
        public int? SupplierAccountId { get; set; }
        public int? AdminId { get; set; }
        public int? CashierId { get; set; }
        public bool? TakeAwayFlag { get; set; }
        public bool? LocalFlag { get; set; }
        public int? DeliveryPersonId { get; set; }
        public string? DeliveryStatus { get; set; }

        public bool? DeliveryTakeaway_Flag { get; set; }
        public bool? Waiter_Flag { get; set; }
        public string? VehicleDetails { get; set; }
        public string? LicnseNumber { get; set; }

        public int? InventoryManagerId { get; set; }
        public int? OtherEmployeeId { get; set; }
        public int? ProductionManagerId { get; set; }
        public int? KitchenUserId { get; set; }
        public int? KitchenSubInventoryId { get; set; }
        public int? KitchenManagerId { get; set; }
        public string? KitchenDescription { get; set; }
        public int? KitchenDepartmentId { get; set; }
        public int? KitchenDepartmentSubInventoryId { get; set; }
        public string? KitchenDepartmentName { get; set; }
        public int? KitchenId { get; set; }
        public int? SessionId   { get; set; }
        public string? TableNumber { get; set; }
        public int? SessionFeedbackSourceId { get; set; }
        public string? SessionStatus { get; set; }
        public string? Phones { get; set; }
        public string? Addresses { get; set; }

    }
}
