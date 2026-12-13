using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using SRMS.Infrustructure.Context;

#nullable disable

namespace SRMS.Infrustructure.Migrations;

[DbContext(typeof(SRMSDbContext))]
[Migration("20261214011100_AddSimulatedMenuOrderPayment")]
public partial class AddSimulatedMenuOrderPayment : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AlterColumn<int>(
            name: "DeliveryPersonId",
            table: "OrderMenu",
            type: "int",
            nullable: true,
            oldClrType: typeof(int),
            oldType: "int");

        migrationBuilder.AddColumn<bool>(
            name: "IsPaymentSimulated",
            table: "OrderMenu",
            type: "bit",
            nullable: true);

        migrationBuilder.Sql("UPDATE [OrderMenu] SET [IsPaymentSimulated] = 0 WHERE [IsPaymentSimulated] IS NULL;");

        migrationBuilder.AlterColumn<bool>(
            name: "IsPaymentSimulated",
            table: "OrderMenu",
            type: "bit",
            nullable: false,
            oldClrType: typeof(bool),
            oldType: "bit",
            oldNullable: true);

        migrationBuilder.AlterColumn<int>(
            name: "PosId",
            table: "OrderPayVia",
            type: "int",
            nullable: true,
            oldClrType: typeof(int),
            oldType: "int");

        migrationBuilder.AddColumn<int>(
            name: "BankId",
            table: "OrderPayVia",
            type: "int",
            nullable: true);

        migrationBuilder.AddColumn<int>(
            name: "PaymentMethodId",
            table: "OrderPayVia",
            type: "int",
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "PaymentType",
            table: "OrderPayVia",
            type: "nvarchar(32)",
            maxLength: 32,
            nullable: true);

        migrationBuilder.Sql("UPDATE [OrderPayVia] SET [PaymentType] = N'legacy' WHERE [PaymentType] IS NULL;");

        migrationBuilder.AlterColumn<string>(
            name: "PaymentType",
            table: "OrderPayVia",
            type: "nvarchar(32)",
            maxLength: 32,
            nullable: false,
            oldClrType: typeof(string),
            oldType: "nvarchar(32)",
            oldMaxLength: 32,
            oldNullable: true);

        migrationBuilder.AddColumn<bool>(
            name: "IsPaymentSimulated",
            table: "OrderPayVia",
            type: "bit",
            nullable: true);

        migrationBuilder.Sql("UPDATE [OrderPayVia] SET [IsPaymentSimulated] = 0 WHERE [IsPaymentSimulated] IS NULL;");

        migrationBuilder.AlterColumn<bool>(
            name: "IsPaymentSimulated",
            table: "OrderPayVia",
            type: "bit",
            nullable: false,
            oldClrType: typeof(bool),
            oldType: "bit",
            oldNullable: true);

        migrationBuilder.AddColumn<string>(
            name: "GatewayReference",
            table: "OrderPayVia",
            type: "nvarchar(100)",
            maxLength: 100,
            nullable: true);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("IF EXISTS (SELECT 1 FROM [OrderMenu] WHERE [DeliveryPersonId] IS NULL) THROW 51000, 'Cannot revert: assign delivery people to orders first.', 1;");
        migrationBuilder.Sql("IF EXISTS (SELECT 1 FROM [OrderPayVia] WHERE [PosId] IS NULL) THROW 51000, 'Cannot revert: assign POS points to bank/delivery payment records first.', 1;");

        migrationBuilder.AlterColumn<int>(
            name: "DeliveryPersonId",
            table: "OrderMenu",
            type: "int",
            nullable: false,
            oldClrType: typeof(int),
            oldType: "int",
            oldNullable: true);

        migrationBuilder.DropColumn(name: "IsPaymentSimulated", table: "OrderMenu");
        migrationBuilder.DropColumn(name: "BankId", table: "OrderPayVia");
        migrationBuilder.DropColumn(name: "PaymentMethodId", table: "OrderPayVia");
        migrationBuilder.DropColumn(name: "PaymentType", table: "OrderPayVia");
        migrationBuilder.DropColumn(name: "IsPaymentSimulated", table: "OrderPayVia");
        migrationBuilder.DropColumn(name: "GatewayReference", table: "OrderPayVia");

        migrationBuilder.AlterColumn<int>(
            name: "PosId",
            table: "OrderPayVia",
            type: "int",
            nullable: false,
            oldClrType: typeof(int),
            oldType: "int",
            oldNullable: true);
    }
}
