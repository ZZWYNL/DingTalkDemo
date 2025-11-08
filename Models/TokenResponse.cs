using System.Text.Json.Serialization;

namespace DingTalkDemo.Models
{
    public class TokenResponse
    {
        [JsonPropertyName("error_code")]
        public int Errcode { get; set; }
        [JsonPropertyName("error_msg")]
        public string Errmsg { get; set; }=string.Empty;
        [JsonPropertyName("access_token")]
        public string AccessToken { get; set; }= string.Empty;
        [JsonPropertyName("expires_in")]
        public int ExpiresIn { get; set; }
    }
}
