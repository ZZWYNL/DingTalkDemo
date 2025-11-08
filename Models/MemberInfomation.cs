using System.Text.Json.Serialization;

namespace DingTalkDemo.Models
{
    public class MemberInfomation
    {
        [JsonPropertyName("errcode")]
        public int Errcode { get; set; }
        [JsonPropertyName("errmsg")]
        public string Errmsg { get; set; } = string.Empty;
        [JsonPropertyName("userid")]
        public string UserId { get; set; }=string.Empty;
        [JsonPropertyName("name")]
        public string Name { get; set; } = string.Empty;
        [JsonPropertyName("mobile")]
        public string Mobile { get; set; } = string.Empty;
        [JsonPropertyName("dept_id_list")]
        public string Department { get; set; } = string.Empty;
        [JsonPropertyName("title")]
        public string Position { get; set; } = string.Empty;
    }
}
