using SRMS.Data.Entities.Identity;

namespace SRMS.Data.AppMetaData
{
    public static class Router
    {
        public const string SingleRoute = "{id}";
        //  Api/v1
        public const string root = "Api";
        public const string version = "v1";
        //public const string Rule = root + "/" + version + "/";
        public const string Rule = "/";
        public static class AccountRouting
        {
            public const string Prefix = Rule + "Account";
            public const string List = Prefix + "/List";
            public const string GetById = Prefix + SingleRoute;
            public const string Create = Prefix + "/Create";
            public const string Edit = Prefix + "/Edit";
            public const string Delete = Prefix + "Delete";

        }

        public static class ApplicationUserRouting
        {
            public const string Prefix = Rule + "User";
            public const string Create = Prefix + "/Create";
            public const string Paginated = Prefix + "/Paginated";
            public const string GetByID = Prefix + SingleRoute;
            public const string GetAll = Prefix + "/GetAll";
            public const string Edit = Prefix + "/Edit";
            public const string Delete = Prefix + "/{Id}";
            public const string ChangePassword = Prefix + "/Change-Password";
        }

      
        public static class Authentication
        {
            public const string Prefix = Rule + "Auth";
            public const string SignIn = Prefix + "/login";
            public const string Logout = Prefix + "/logout";
            public const string RefreshToken = Prefix + "/Refresh-Token";
            public const string ValidateToken = Prefix + "/Validate-Token";
            public const string ConfirmEmail = "/Api/Authentication/ConfirmEmail";
            public const string SendResetPasswordCode = Prefix + "/SendResetPasswordCode";
            public const string ConfirmResetPasswordCode = Prefix + "/ConfirmResetPasswordCode";
            public const string ResetPassword = Prefix + "/ResetPassword";

        }


        public static class AuthorizationRouting
        {
            public const string PrefixAuth = Rule + "AuthorizationRouting";
            public const string UpdateUserRoles = PrefixAuth + "/Update-User-Roles";
            public const string ManageUserRoles = PrefixAuth + "/Manage-User-Roles/{UserId}";

        }
        public static class ClaimApp
        {
            public const string Claims = Rule + "/Claims";
            public const string ManageUserClaims = Claims + "/Manage-User-Claims/{Id}";
            public const string UpdateUserClaims = Claims + "/Update-User-Claims";


        }
        public static class RoleApp
        {
            public const string Roles = Rule + "Roles";
            public const string Create = Roles + "/Create";
            public const string Edit = Roles + "/Edit";
            public const string Delete = Roles + "/Delete/{id}";
            public const string RoleList = Roles + "/Role-List";
            public const string Pagination = Roles + "/Pagination";
            public const string GetRoleById = Roles + "/Role-By-Id/{id}";
            public const string ManageRolePermissions = Roles + "/Manage-Role-Permissions/{Id}";
            public const string UpdateRolePermissions = Roles + "/Update-Role-Permissions";

        }

        public static class DepartmentEmployee
        {
            public const string DeptEmpPrefix = Rule + "DepartmentEmployee";
            public const string Create = DeptEmpPrefix + "/Create";
            public const string Edit = DeptEmpPrefix + "/Edit";
            public const string Delete = DeptEmpPrefix + "/Delete/{id}";
            public const string Pagination = DeptEmpPrefix + "/Pagination";
            public const string GetDeptEmpById = DeptEmpPrefix + "/DeptEmp-By-Id/{id}";
            public const string AllDeptEmployee = DeptEmpPrefix + "/GetAllDepartmentEmployee";
            public const string EmployeeAssignments = DeptEmpPrefix + "/EmployeeAssignments";
            public const string AssignEmployee = DeptEmpPrefix + "/AssignEmployee";
        }

        public static class BanksRoute
        {
            public const string BankPrefix = Rule + "Bank";
            public const string Create = BankPrefix + "/Create";
            public const string Edit = BankPrefix + "/Edit";
            public const string Delete = BankPrefix + "/Delete/{id}";
            public const string Pagination = BankPrefix + "/Pagination";
            public const string GetBankById = BankPrefix + "/Bank-By-Id/{id}";
            public const string AllBanks = BankPrefix + "/GetAllBanks";
        }

    }
}
