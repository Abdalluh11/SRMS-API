using Microsoft.EntityFrameworkCore;
using SRMS.Data.Entities.ViewModels;
using System;
// Models/ViewModels/vw_UserFullDetails.cs
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRMS.Data.Entities.ViewModels
{

    //    public class vw_UserFullDetails
    //    {
    //        // 1. AspNetUsers
    //        public int? UserId { get; set; }
    //        public string? UserName { get; set; }
    //        public string? Email { get; set; }
    //        public string userType { get; set; } = string.Empty;
    //        public bool? IsActive { get; set; }

    //        // 2. Role
    //        public string? RoleName { get; set; }

    //        // 3. Party
    //        public string? FirstName { get; set; }
    //        public string? MiddleName { get; set; }
    //        public string? LastName { get; set; }
    //        public string? PartyType { get; set; }

    //        // 4. PartiesPhone
    //        public string? Phone { get; set; }

    //        // 5. PartiesAddress
    //        public string? City { get; set; }
    //        public string? Street { get; set; }
    //        public string? ApartmentNumber { get; set; }

    //        // 6. Employee
    //        public decimal? Salary { get; set; }
    //        public DateTime HireDate { get; set; }
    //        public string? ImageUrl { get; set; }
    //        public string? JobName { get; set; }
    //        public int? DepartmentId { get; set; }
    //        public int? empAccountId { get; set; }

    //        // 7. Cashier
    //        public bool? LocalFlag { get; set; }
    //        public bool? TakeAwayFlag { get; set; }

    //        // 8. DeliveryPerson
    //        public string? VehicleDetails { get; set; }
    //        public string? LicnseNumber { get; set; }
    //        public bool? DeliveryTakeaway_Flag { get; set; }
    //        public bool? Waiter_Flag { get; set; }
    //        public string? statusDelivery { get; set; }

    //        // 9. Supplier
    //        public int? supAccountId { get; set; }

    //        // 10. Customer
    //        public int? cusFeedbackSourceId { get; set; }

    //        // 11. PosSale
    //        public int? PaymentMethodId { get; set; }
    //        public string? Description { get; set; }
    //        public int? posAccountId { get; set; }

    //        // 12. Session
    //        public string? TableNumber { get; set; }
    //        public string? Status { get; set; }
    //        public int? sessionFeedbackSourceId { get; set; }

    //        // 13. Kitchen
    //        public int? InvenKitchen { get; set; }
    //        public int? managedKitchen { get; set; }
    //        public string? DescKitchen { get; set; }

    //        // 14. KitchenDepartment
    //        public int? InvenKitchenDept { get; set; }
    //        public string? NameKitchenDept { get; set; }
    //        public int? KitchenId { get; set; }

    //        // 15. MainInventory
    //        public int? MainInvMangedId { get; set; }
    //        public int? InventoryId { get; set; }
    //    }

    [Keyless]
    [Table("v_UserPartyDetails")]

    public class UserPartyDetails
    {
        public string? UserId { get; set; }
        public string? UserName { get; set; }
        public string? Email { get; set; }
        public string? PhoneNumber { get; set; }
        public bool? IsActive { get; set; }
        public bool? SystemUser { get; set; }

        public string? PartyId { get; set; }
        public int? PartyType { get; set; }

        public string? FirstName { get; set; }
        public string? MiddleName { get; set; }
        public string? LastName { get; set; }
        public string? FullName { get; set; }

        public string? EmployeeId { get; set; }
        public string? ImageUrl { get; set; }
        public decimal? Salary { get; set; }
        public string? JobName { get; set; }
        public DateTime? HireDate { get; set; }
        public string? AccountId { get; set; }
        public string? DepartmentId { get; set; }
        public string? DepartmentName { get; set; }

        public string? CustomerId { get; set; }
        public string? CustomerFeedbackSourceId { get; set; }

        public string? SupplierId { get; set; }
        public string? SupplierAccountId { get; set; }

        public string? AdminId { get; set; }

        public string? CashierId { get; set; }
        public bool? TakeAwayFlag { get; set; }
        public bool? LocalFlag { get; set; }

        public string? DeliveryPersonId { get; set; }
        public int? DeliveryStatus { get; set; }
        public bool? DeliveryTakeaway_Flag { get; set; }
        public bool? Waiter_Flag { get; set; }
        public string? VehicleDetails { get; set; }
        public string? LicnseNumber { get; set; }

        public string? InventoryManagerId { get; set; }
        public string? OtherEmployeeId { get; set; }
        public string? ProductionManagerId { get; set; }

        public string? KitchenUserId { get; set; }
        public string? KitchenSubInventoryId { get; set; }
        public string? KitchenManagerId { get; set; }
        public string? KitchenDescription { get; set; }

        public string? KitchenDepartmentId { get; set; }
        public string? KitchenDepartmentSubInventoryId { get; set; }
        public string? KitchenDepartmentName { get; set; }
        public string? KitchenId { get; set; }

        public string? SessionId { get; set; }
        public string? TableNumber { get; set; }
        public string? SessionFeedbackSourceId { get; set; }
        public int? SessionStatus { get; set; }

        public string? Phones { get; set; }
        public string? Addresses { get; set; }

        //public static explicit operator UserPartyDetails(Microsoft.Data.SqlClient.SqlDataReader v)
        //{
        //    throw new NotImplementedException();
        //}
    }


}
