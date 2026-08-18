using System.Text.Json.Serialization;

namespace SRMS.Data.Results
{
    public class JwtAuthResult
    {
   
        [JsonPropertyName("access_token")]
        public string AccessToken { get; set; } = string.Empty;

        [JsonPropertyName("token_type")]
        public string TokenType { get; set; } = "Bearer";

        [JsonPropertyName("expires_in")]
        public int ExpiresIn { get; set; }

        [JsonPropertyName("exp")]
        public long Exp { get; set; }

        [JsonPropertyName("refresh_token")]
        public string RefreshToken { get; set; } = string.Empty;
    }



    public class RefreshToken
    {
        public string UserName { get; set; } = string.Empty;
        public string TokenString { get; set; } = string.Empty;
        public DateTime ExpireAt { get; set; }
    }


}
