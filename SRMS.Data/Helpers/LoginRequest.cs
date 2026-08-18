namespace SRMS.Data.Helpers
{
    public class LoginRequest
    {
        public LoginRequest(string username, string password)
        {
            Username = username;
            Password = password;
            //Rememberme = rememberme;
        }
        public string Username { get; set; } = null!;
        public string Password { get; set; } = null!;
        //public bool Rememberme { get; set; } = false;

    }



    public class UserReuest
    {
        public int? Id { get; set; }  // أو string حسب الحاجة
        public string? Name { get; set; }
        public string? Email { get; set; }
        public string? Avatar { get; set; }
        public List<string>? Roles { get; set; }
        public List<string>? Permissions { get; set; }
    }

}
