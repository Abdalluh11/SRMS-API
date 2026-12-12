using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SRMS.Infrustructure.Migrations
{
    /// <inheritdoc />
    public partial class CheckPendingModelChanges : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "vw_UserFullDetails");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "vw_UserFullDetails",
                columns: table => new
                {
                    ApartmentNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    City = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DeliveryTakeaway_Flag = table.Column<bool>(type: "bit", nullable: true),
                    DepartmentId = table.Column<int>(type: "int", nullable: true),
                    DescKitchen = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FirstName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    HireDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ImageUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    InvenKitchen = table.Column<int>(type: "int", nullable: true),
                    InvenKitchenDept = table.Column<int>(type: "int", nullable: true),
                    InventoryId = table.Column<int>(type: "int", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: true),
                    JobName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    KitchenId = table.Column<int>(type: "int", nullable: true),
                    LastName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LicnseNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LocalFlag = table.Column<bool>(type: "bit", nullable: true),
                    MainInvMangedId = table.Column<int>(type: "int", nullable: true),
                    MiddleName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NameKitchenDept = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PartyType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PaymentMethodId = table.Column<int>(type: "int", nullable: true),
                    Phone = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RoleName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Salary = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Street = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TableNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TakeAwayFlag = table.Column<bool>(type: "bit", nullable: true),
                    UserId = table.Column<int>(type: "int", nullable: true),
                    UserName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    VehicleDetails = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Waiter_Flag = table.Column<bool>(type: "bit", nullable: true),
                    cusFeedbackSourceId = table.Column<int>(type: "int", nullable: true),
                    empAccountId = table.Column<int>(type: "int", nullable: true),
                    managedKitchen = table.Column<int>(type: "int", nullable: true),
                    posAccountId = table.Column<int>(type: "int", nullable: true),
                    sessionFeedbackSourceId = table.Column<int>(type: "int", nullable: true),
                    statusDelivery = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    supAccountId = table.Column<int>(type: "int", nullable: true),
                    userType = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                });
        }
    }
}
