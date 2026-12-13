using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using SRMS.Data.DTOs;
using SRMS.Data.Entities;
using SRMS.Data.Entities.ViewModels;
using SRMS.Infrustructure.Abstracts;
using SRMS.Infrustructure.Context;
using SRMS.Infrustructure.InfrustructureBases;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRMS.Infrustructure.Repositories
{
    public class UserPartyDetailsRepository : GenericRepositoryAsync<UserPartyDetails>, IUserPartyDetailsRepository
    {
        #region Fields
        private readonly string _connectionString;
        private readonly DbSet<UserPartyDetails> _userPartyDetails;
        #endregion

        #region Constructor
        public UserPartyDetailsRepository(SRMSDbContext dbContext) : base(dbContext)
        {
            _userPartyDetails = dbContext.Set<UserPartyDetails>();
            _connectionString = dbContext.Database.GetConnectionString();
        }
        private bool? GetNullableBool(SqlDataReader reader, string columnName)
        {
            var value = reader[columnName];

            if (value == DBNull.Value || value == null)
                return null;

            if (value is bool boolValue)
                return boolValue;

            if (value is int intValue)
                return intValue != 0;

            if (value is long longValue)
                return longValue != 0;

            if (value is byte byteValue)
                return byteValue != 0;

            if (value is string stringValue)
            {
                if (bool.TryParse(stringValue, out var result))
                    return result;

                if (int.TryParse(stringValue, out var number))
                    return number != 0;

                if (stringValue.Equals("yes", StringComparison.OrdinalIgnoreCase))
                    return true;

                if (stringValue.Equals("no", StringComparison.OrdinalIgnoreCase))
                    return false;
            }

            return null;
        }
        private UserRespone MapUser(SqlDataReader reader)
        {
            return new UserRespone
            {
                UserId = reader["UserId"] == DBNull.Value ? null : Convert.ToInt32(reader["UserId"]),
                UserName = reader["UserName"] == DBNull.Value ? string.Empty : reader["UserName"].ToString()!,
                Email = reader["Email"] == DBNull.Value ? string.Empty : reader["Email"].ToString()!,
                PhoneNumber = reader["PhoneNumber"] == DBNull.Value ? null : reader["PhoneNumber"].ToString(),
                IsActive =  GetNullableBool(reader, "IsActive") ?? true,
                //reader["IsActive"] == DBNull.Value || Convert.ToBoolean(reader["IsActive"]),

                SystemUser = reader["SystemUser"] == DBNull.Value ? null : reader["SystemUser"].ToString(),
                PartyId = reader["PartyId"] == DBNull.Value ? null : Convert.ToInt32(reader["PartyId"]),
                PartyType = reader["PartyType"] == DBNull.Value ? null : reader["PartyType"].ToString(),
                FirstName = reader["FirstName"] == DBNull.Value ? null : reader["FirstName"].ToString(),
                MiddleName = reader["MiddleName"] == DBNull.Value ? null : reader["MiddleName"].ToString(),
                LastName = reader["LastName"] == DBNull.Value ? null : reader["LastName"].ToString(),
                FullName = reader["FullName"] == DBNull.Value ? null : reader["FullName"].ToString(),

                EmployeeId = reader["EmployeeId"] == DBNull.Value ? null : Convert.ToInt32(reader["EmployeeId"]),
                ImageUrl = reader["ImageUrl"] == DBNull.Value ? null : reader["ImageUrl"].ToString(),
                Salary = reader["Salary"] == DBNull.Value ? null : Convert.ToDecimal(reader["Salary"]),
                JobName = reader["JobName"] == DBNull.Value ? null : reader["JobName"].ToString(),
                HireDate = reader["HireDate"] == DBNull.Value ? null : Convert.ToDateTime(reader["HireDate"]),

                AccountId = reader["AccountId"] == DBNull.Value ? null : Convert.ToInt32(reader["AccountId"]),
                DepartmentId = reader["DepartmentId"] == DBNull.Value ? null : Convert.ToInt32(reader["DepartmentId"]),
                DepartmentName = reader["DepartmentName"] == DBNull.Value ? null : reader["DepartmentName"].ToString(),

                CustomerId = reader["CustomerId"] == DBNull.Value ? null : Convert.ToInt32(reader["CustomerId"]),
                SupplierId = reader["SupplierId"] == DBNull.Value ? null : Convert.ToInt32(reader["SupplierId"]),
                SupplierAccountId = reader["SupplierAccountId"] == DBNull.Value ? null : Convert.ToInt32(reader["SupplierAccountId"]),
                AdminId = reader["AdminId"] == DBNull.Value ? null : Convert.ToInt32(reader["AdminId"]),
                CashierId = reader["CashierId"] == DBNull.Value ? null : Convert.ToInt32(reader["CashierId"]),

                TakeAwayFlag = GetNullableBool(reader, "TakeAwayFlag"),
                LocalFlag = GetNullableBool(reader, "LocalFlag"),
                //TakeAwayFlage = reader["TakeAwayFlage"] == DBNull.Value ? null : Convert.ToBoolean(reader["TakeAwayFlage"]),
                //LocalFlag = reader["LocalFlag"] == DBNull.Value ? null : Convert.ToBoolean(reader["LocalFlag"]),

                DeliveryPersonId = reader["DeliveryPersonId"] == DBNull.Value ? null : Convert.ToInt32(reader["DeliveryPersonId"]),
                DeliveryStatus = reader["DeliveryStatus"] == DBNull.Value ? null : reader["DeliveryStatus"].ToString(),

                //DeliveryTakeaway_Flag = reader["DeliveryTakeaway_Flag"] == DBNull.Value
                //    ? null
                //    : Convert.ToBoolean(reader["DeliveryTakeaway_Flag"]),

                //Waiter_Flag = reader["Waiter_Flag"] == DBNull.Value
                //    ? null
                //    : Convert.ToBoolean(reader["Waiter_Flag"]),
                DeliveryTakeaway_Flag = GetNullableBool(reader, "DeliveryTakeaway_Flag"),
                Waiter_Flag = GetNullableBool(reader, "Waiter_Flag"),
                VehicleDetails = reader["VehicleDetails"] == DBNull.Value ? null : reader["VehicleDetails"].ToString(),
                LicnseNumber = reader["LicnseNumber"] == DBNull.Value ? null : reader["LicnseNumber"].ToString(),

                InventoryManagerId = reader["InventoryManagerId"] == DBNull.Value ? null : Convert.ToInt32(reader["InventoryManagerId"]),
                OtherEmployeeId = reader["OtherEmployeeId"] == DBNull.Value ? null : Convert.ToInt32(reader["OtherEmployeeId"]),
                ProductionManagerId = reader["ProductionManagerId"] == DBNull.Value ? null : Convert.ToInt32(reader["ProductionManagerId"]),
                KitchenUserId = reader["KitchenUserId"] == DBNull.Value ? null : Convert.ToInt32(reader["KitchenUserId"]),
                KitchenSubInventoryId = reader["KitchenSubInventoryId"] == DBNull.Value ? null : Convert.ToInt32(reader["KitchenSubInventoryId"]),
                KitchenManagerId = reader["KitchenManagerId"] == DBNull.Value ? null : Convert.ToInt32(reader["KitchenManagerId"]),
                KitchenDescription = reader["KitchenDescription"] == DBNull.Value
    ? null
    : reader["KitchenDescription"].ToString(),
                KitchenDepartmentId = reader["KitchenDepartmentId"] == DBNull.Value ? null : Convert.ToInt32(reader["KitchenDepartmentId"]),
                KitchenDepartmentSubInventoryId = reader["KitchenDepartmentSubInventoryId"] == DBNull.Value ? null : Convert.ToInt32(reader["KitchenDepartmentSubInventoryId"]),
                KitchenDepartmentName = reader["KitchenDepartmentName"] == DBNull.Value ? null : reader["KitchenDepartmentName"].ToString(),
                KitchenId = reader["KitchenId"] == DBNull.Value ? null : Convert.ToInt32(reader["KitchenId"]),

                SessionId = reader["SessionId"] == DBNull.Value ? null : Convert.ToInt32(reader["SessionId"]),
                TableNumber = reader["TableNumber"] == DBNull.Value ? null : reader["TableNumber"].ToString(),
                SessionFeedbackSourceId = reader["SessionFeedbackSourceId"] == DBNull.Value ? null : Convert.ToInt32(reader["SessionFeedbackSourceId"]),
                SessionStatus = reader["SessionStatus"] == DBNull.Value ? null : reader["SessionStatus"].ToString(),

                Phones = reader["Phones"] == DBNull.Value ? null : reader["Phones"].ToString(),
                Addresses = reader["Addresses"] == DBNull.Value ? null : reader["Addresses"].ToString()
            };
        }

       
        
        
        public async Task<List<UserRespone>> GetAllAsync()
        {


            var list = new List<UserRespone>();

            using var conn = new SqlConnection(_connectionString);
            await conn.OpenAsync();

            using var cmd = new SqlCommand("SELECT * FROM v_UserPartyDetails", conn);
            using var reader = await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                list.Add(MapUser(reader));
            }

                return list;

        }



        public async Task<List<UserRespone>> GetEmployeesAsync()
        {
            var list = new List<UserRespone>();

            using var conn = new SqlConnection(_connectionString);
            await conn.OpenAsync();

            using var cmd = new SqlCommand(
                "SELECT employeeView.* FROM dbo.v_UserPartyDetails AS employeeView " +
                "WHERE employeeView.EmployeeId IS NOT NULL " +
                "AND NOT EXISTS (" +
                "SELECT 1 FROM dbo.Employee AS employee " +
                "WHERE employee.Id = TRY_CONVERT(int, employeeView.EmployeeId) " +
                "AND employee.IsDeleted = 1)",
                conn);

            using var reader = await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                list.Add(MapUser(reader));
            }

            return list;
        }

        public async Task<List<UserRespone>> GetSuppliersAsync()
        {
            var list = new List<UserRespone>();

            using var conn = new SqlConnection(_connectionString);
            await conn.OpenAsync();

            using var cmd = new SqlCommand(
                "SELECT * FROM v_UserPartyDetails WHERE SupplierId IS NOT NULL",
                conn);

            using var reader = await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                list.Add(MapUser(reader));
            }

            return list;
        }
        #endregion


    }
}
