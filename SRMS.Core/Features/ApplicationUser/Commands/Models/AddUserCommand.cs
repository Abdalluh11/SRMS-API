using MediatR;
using SRMS.Core.Bases;
using SRMS.Data.DTOs;
using SRMS.Data.Entities;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SRMS.Core.Features.ApplicationUser.Commands.Models
{
    public class AddUserCommand : IRequest<Response<string>>
    {

        public string UserName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string Password { get; set; } = null!;
        public string ConfirmPassword { get; set; } = null!;

        public string UserType { get; set; } = null!;

        public int roleId { get; set; } 

        // for supplier ,  Pos sale , Employee
        public int? AccountId { get; set; }

        // for session
        public string? TableNumber { get; set; }

     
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
        //public string? ImageUrl { get; set; }
        public decimal? Salary { get; set; }
        public string? JobName { get; set; }
        public int? DepartmentId { get; set; }


        // for delivery person , Cashier
        public bool? DeliveryTakeaway_Flag { get; set; }
        public bool? Waiter_Flag { get; set; }
        

        // for Delivery person
        public string? VehicleDetails { get; set; }
        public string? LicnseNumber { get; set; }

        // for customer

        // for Cashier

        // for Admin

        // for OtherEmployee

        // for production manager

    }
}
