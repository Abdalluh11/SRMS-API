using System.Security.Claims;

namespace SRMS.Data.Helpers
{
    public static class ClaimsStore
    {
        public static List<Claim> claims = new()
        {
            new Claim("Create Account","false"),
            new Claim("Edit Account","false"),
            new Claim("Delete Account","false"),
            new Claim("Create Role","false"),
            new Claim("Edit Role","false"),
            new Claim("Delete Role","false"),
        };



    }
}
