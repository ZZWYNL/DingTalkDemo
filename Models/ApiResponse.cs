using System.Text.Json.Serialization;

namespace DingTalkDemo.Models
{
    public class ApiResponse
    {
        [JsonPropertyName("errcode")]
        public int Errcode { get; set; }
        [JsonPropertyName("errmsg")]
        public string Errmsg { get; set; } = string.Empty;
    }
}
