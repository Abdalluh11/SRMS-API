//using Microsoft.EntityFrameworkCore;
//using SRMS.Data.Entities;
//using SRMS.Data.Entities.ViewModels;
//using SRMS.Infrustructure.Abstracts;
//using SRMS.Infrustructure.Context;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace SRMS.Infrustructure.Repositories
//{
//    public class UserViewRepository(SRMSDbContext dbContext) : IUserViewRepository
//    {


//        private readonly DbSet<vw_UserFullDetails> _context = dbContext.Set<vw_UserFullDetails>();



//        public List<vw_UserFullDetails> GetAllUsers()
//        {
//            return _context.ToList();
//        }

//        public vw_UserFullDetails GetUserById(int id)
//        {
//            return _context.FirstOrDefault(x => x.UserId == id);
//        }

//        public List<vw_UserFullDetails> GetUsersByRole(string roleName)
//        {
//            return _context
//                .Where(x => x.RoleName == roleName)
//                .ToList();
//        }

//        public List<vw_UserFullDetails> GetEmployees()
//        {
//            return _context
//                .Where(x => x.RoleName == "Employee")
//                .ToList();
//        }

//        public List<vw_UserFullDetails> GetCustomers()
//        {
//            return _context
//                .Where(x => x.RoleName == "Customer")
//                .ToList();
//        }

//    }
//}




using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using SRMS.Data.Entities;
using SRMS.Data.Entities.ViewModels;
using SRMS.Infrustructure.Abstracts;
using SRMS.Infrustructure.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRMS.Infrustructure.Repositories
{
    //public class UserViewRepository(SRMSDbContext context) : IUserViewRepository
    public class UserViewRepository() : IUserViewRepository
    {
        //private readonly string _connectionString = context.Database.GetConnectionString();
        //public async Task<List<vw_UserFullDetails>> GetAllUsersAsync()
        //{
        //    var list = new List<vw_UserFullDetails>();

        //    using var conn = new SqlConnection(_connectionString);
        //    await conn.OpenAsync();

        //    using var cmd = new SqlCommand("SELECT * FROM vw_UserFullDetails", conn);
        //    using var reader = await cmd.ExecuteReaderAsync();

        //    while (await reader.ReadAsync())
        //    {
        //        list.Add(MapUser(reader));
        //    }

        //    return list;
        //}
        //public async Task<vw_UserFullDetails?> GetUserByIdAsync(int id)
        //{
        //    using var conn = new SqlConnection(_connectionString);
        //    await conn.OpenAsync();

        //    using var cmd = new SqlCommand("SELECT * FROM vw_UserFullDetails WHERE UserId = @id", conn);
        //    cmd.Parameters.AddWithValue("@id", id);

        //    using var reader = await cmd.ExecuteReaderAsync();

        //    if (await reader.ReadAsync())
        //    {
        //        return MapUser(reader);
        //    }

        //    return null;
        //}
        //public async Task<vw_UserFullDetails?> GetAllEmployee()
        //{
        //    using var conn = new SqlConnection(_connectionString);
        //    await conn.OpenAsync();

        //    using var cmd = new SqlCommand(
        //        "SELECT * FROM vw_UserFullDetails WHERE userType = @usertype AND PartyType = @partyType",
        //        conn);

        //    cmd.Parameters.AddWithValue("@usertype", "Party");
        //    cmd.Parameters.AddWithValue("@partyType", "Employee");

        //    using var reader = await cmd.ExecuteReaderAsync();

        //    if (await reader.ReadAsync())
        //    {
        //        return MapUser(reader);
        //    }

        //    return null;
        //}
        //public async Task<vw_UserFullDetails?> GetAllCustomer()
        //{
        //    using var conn = new SqlConnection(_connectionString);
        //    await conn.OpenAsync();

        //    using var cmd = new SqlCommand(
        //        "SELECT * FROM vw_UserFullDetails WHERE userType = @usertype AND PartyType = @partyType",
        //        conn);

        //    cmd.Parameters.AddWithValue("@usertype", "Party");
        //    cmd.Parameters.AddWithValue("@partyType", "Customer");

        //    using var reader = await cmd.ExecuteReaderAsync();

        //    if (await reader.ReadAsync())
        //    {
        //        return MapUser(reader);
        //    }

        //    return null;
        //}
        //public async Task<vw_UserFullDetails?> GetAllSupplier()
        //{
        //    using var conn = new SqlConnection(_connectionString);
        //    await conn.OpenAsync();

        //    using var cmd = new SqlCommand(
        //        "SELECT * FROM vw_UserFullDetails WHERE userType = @usertype AND PartyType = @partyType",
        //        conn);

        //    cmd.Parameters.AddWithValue("@usertype", "Party");
        //    cmd.Parameters.AddWithValue("@partyType", "Supplier");

        //    using var reader = await cmd.ExecuteReaderAsync();

        //    if (await reader.ReadAsync())
        //    {
        //        return MapUser(reader);
        //    }

        //    return null;
        //}
        //public async Task<vw_UserFullDetails?> GetAllKitchen()
        //{
        //    using var conn = new SqlConnection(_connectionString);
        //    await conn.OpenAsync();

        //    using var cmd = new SqlCommand(
        //        "SELECT * FROM vw_UserFullDetails WHERE userType = @usertype",
        //        conn);

        //    cmd.Parameters.AddWithValue("@usertype", "Kitchen");

        //    using var reader = await cmd.ExecuteReaderAsync();

        //    if (await reader.ReadAsync())
        //    {
        //        return MapUser(reader);
        //    }

        //    return null;
        //}
        //public async Task<vw_UserFullDetails?> GetAllKitchenDepartment()
        //{
        //    using var conn = new SqlConnection(_connectionString);
        //    await conn.OpenAsync();

        //    using var cmd = new SqlCommand(
        //        "SELECT * FROM vw_UserFullDetails WHERE userType = @usertype",
        //        conn);

        //    cmd.Parameters.AddWithValue("@usertype", "KitchenDepartment");


        //    using var reader = await cmd.ExecuteReaderAsync();

        //    if (await reader.ReadAsync())
        //    {
        //        return MapUser(reader);
        //    }

        //    return null;
        //}
        //public async Task<vw_UserFullDetails?> GetAllSession()
        //{
        //    using var conn = new SqlConnection(_connectionString);
        //    await conn.OpenAsync();

        //    using var cmd = new SqlCommand(
        //        "SELECT * FROM vw_UserFullDetails WHERE userType = @usertype",
        //        conn);

        //    cmd.Parameters.AddWithValue("@usertype", "KitchenDepartment");


        //    using var reader = await cmd.ExecuteReaderAsync();

        //    if (await reader.ReadAsync())
        //    {
        //        return MapUser(reader);
        //    }

        //    return null;
        //}
        //public async Task<vw_UserFullDetails?> GetAllPosSale()
        //{
        //    using var conn = new SqlConnection(_connectionString);
        //    await conn.OpenAsync();

        //    using var cmd = new SqlCommand(
        //        "SELECT * FROM vw_UserFullDetails WHERE userType = @usertype",
        //        conn);

        //    cmd.Parameters.AddWithValue("@usertype", "PosSale");


        //    using var reader = await cmd.ExecuteReaderAsync();

        //    if (await reader.ReadAsync())
        //    {
        //        return MapUser(reader);
        //    }

        //    return null;
        //}
        //public async Task<vw_UserFullDetails?> GetAllMainInventory()
        //{
        //    using var conn = new SqlConnection(_connectionString);
        //    await conn.OpenAsync();

        //    using var cmd = new SqlCommand(
        //        "SELECT * FROM vw_UserFullDetails WHERE userType = @usertype",
        //        conn);

        //    cmd.Parameters.AddWithValue("@usertype", "MainInventory");


        //    using var reader = await cmd.ExecuteReaderAsync();

        //    if (await reader.ReadAsync())
        //    {
        //        return MapUser(reader);
        //    }

        //    return null;
        //}




        //private vw_UserFullDetails MapUser(SqlDataReader reader)
        //{
        //    return new vw_UserFullDetails
        //    {
        //        UserId = ToInt(reader["UserId"]) ?? 0,
        //        UserName = ToString(reader["UserName"]) ?? " ",
        //        Email = ToString(reader["Email"]) ?? " ",
        //        IsActive = ToBool(reader["IsActive"]) ?? false,
        //        RoleName = ToString(reader["RoleName"]) ?? " ",
        //        FirstName = ToString(reader["FirstName"]) ?? " ",
        //        MiddleName = ToString(reader["MiddleName"]) ?? " ",
        //        LastName = ToString(reader["LastName"]) ?? " ",
        //        PartyType = ToString(reader["PartyType"]) ?? " ",
        //        Phone = ToString(reader["Phone"]) ?? " ",
        //        City = ToString(reader["City"]) ?? " ",
        //        Street = ToString(reader["Street"]) ?? " ",
        //        ApartmentNumber = ToString(reader["ApartmentNumber"]) ?? " ",
        //        Salary = ToDecimal(reader["Salary"]) ?? 0,
        //        HireDate = ToDateTime(reader["HireDate"]) ?? DateTime.UtcNow,
        //        ImageUrl = ToString(reader["ImageUrl"]) ?? " ",
        //        JobName = ToString(reader["JobName"]) ?? " ",
        //        DepartmentId = ToInt(reader["DepartmentId"]) ?? 1,
        //        empAccountId = ToInt(reader["empAccountId"]) ?? 0,
        //        LocalFlag = ToBool(reader["LocalFlag"]) ?? false,
        //        TakeAwayFlag = ToBool(reader["TakeAwayFlag"]) ?? false,
        //        VehicleDetails = ToString(reader["VehicleDetails"]) ?? " ",
        //        LicnseNumber = ToString(reader["LicnseNumber"]) ?? " ",
        //        DeliveryTakeaway_Flag = ToBool(reader["DeliveryTakeaway_Flag"]) ?? false,
        //        Waiter_Flag = ToBool(reader["Waiter_Flag"]) ?? false,
        //        statusDelivery = ToString(reader["statusDelivery"]) ?? " ",
        //        supAccountId = ToInt(reader["supAccountId"]) ?? 0,
        //        cusFeedbackSourceId = ToInt(reader["cusFeedbackSourceId"]) ?? 0,
        //        PaymentMethodId = ToInt(reader["PaymentMethodId"]) ?? 0,
        //        Description = ToString(reader["Description"]) ?? " ",
        //        posAccountId = ToInt(reader["posAccountId"]) ?? 0,
        //        TableNumber = ToString(reader["TableNumber"]) ?? " ",
        //        Status = ToString(reader["Status"]) ?? " ",
        //        sessionFeedbackSourceId = ToInt(reader["sessionFeedbackSourceId"]) ?? 0,
        //        InvenKitchen = ToInt(reader["InvenKitchen"]) ?? 0,
        //        managedKitchen = ToInt(reader["managedKitchen"]) ?? 0,
        //        DescKitchen = ToString(reader["DescKitchen"]) ?? " ",
        //        InvenKitchenDept = ToInt(reader["InvenKitchenDept"]) ?? 0,
        //        NameKitchenDept = ToString(reader["NameKitchenDept"]) ?? " ",
        //        KitchenId = ToInt(reader["KitchenId"]) ?? 0,
        //        MainInvMangedId = ToInt(reader["MainInvMangedId"]) ?? 0,
        //        InventoryId = ToInt(reader["InventoryId"]) ?? 0
        //    };
        //}

        //private int? ToInt(object value) => value == DBNull.Value ? null : Convert.ToInt32(value);
        //private string? ToString(object value) => value == DBNull.Value ? null : value.ToString();
        //private bool? ToBool(object value) => value == DBNull.Value ? null : Convert.ToBoolean(value);
        //private decimal? ToDecimal(object value) => value == DBNull.Value ? null : Convert.ToDecimal(value);
        //private DateTime? ToDateTime(object value) => value == DBNull.Value ? null : Convert.ToDateTime(value);
    }
}
