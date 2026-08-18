using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRMS.Data.DTOs
{
    
    public class UserDTOs
    {
            public int? id {  get; set; }
            public string UserName { get; set; } = null!;
            public string Email { get; set; } = null!;
            public string Password { get; set; } = null!;
            public string ConfirmPassword { get; set; } = null!;
             public string UserType { get; set; } = null!;
            public bool IsActive { get; set; } = true;
            public int roleId { get; set; }
            
            // for supplier ,  Pos sale , Employee , 
            public int? AccountId { get; set; }
            
            // for session
            public string? TableNumber { get; set; }
            public bool? SessionStatus { get; set; }
            

            // for Pos sale
            public int? PaymentMethodId { get; set; }    // 2


            // for Pos sale , Kitchen
            public string? Description { get; set; }

            // for Pos Sale , party
            public string? PartyTypePos { get; set; }


            // for party
            public string? FirstName { get; set; }
            public string? MiddleName { get; set; }
            public string? LastName { get; set; }

            // for parties phone
            public string? Phone { get; set; }

            // for parties address
            public string? City { get; set; }
            public string? Street { get; set; }
            public string? ApartmentNumber { get; set; }

            // for Main Inventory , Kitchen
            public int? ManageId { get; set; }


            // for Kitchen Departments
            public int? KitchenId { get; set; }
            public string? Name { get; set; }

           

            //  for employee 
            public string? ImageUrl { get; set; } = string.Empty;
            public decimal? Salary { get; set; }
            public string? JobName { get; set; }
            public int? DepartmentId { get; set; }

          
            // for delivery person , Cashier
            public bool? DeliveryTakeaway_Flag { get; set; }
            public bool? Waiter_Flag { get; set; }


            // for Delivery person
            public string? VehicleDetails { get; set; }
            public string? LicnseNumber { get; set; }
            public string? Status { get; set; }

            // for customer

            // for Cashier

            // for Admin

            // for OtherEmployee

            // for production manager

        public int? FeedbackSourceId { get; set; }
    }
}
