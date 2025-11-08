using System.Text.Json.Serialization;

namespace DingTalkDemo.Models
{
    public class MemberListResponse
    {
        [JsonPropertyName("errcode")]
        public int Errcode { get; set; }
        [JsonPropertyName("errmsg")]
        public string Errmsg { get; set; } = string.Empty;
        [JsonPropertyName("result")]
        public ResultData Result { get; set;} = new();
    }
    public class ResultData
    {
        [JsonPropertyName("list")]
        public List<Member> Userlist { get; set; } = new();
    }

    public class Member
    {
        [JsonPropertyName("errcode")]
        public int Errcode { get; set; }
        [JsonPropertyName("errmsg")]
        public string Errmsg { get; set; } = string.Empty;
        [JsonPropertyName("userid")]
        public string UserId { get; set; } = string.Empty;
        [JsonPropertyName("name")]
        public string Name { get; set; } = string.Empty;
        [JsonPropertyName("mobile")]
        public string Mobile { get; set; } = string.Empty;
        [JsonPropertyName("dept_id_list")]
        public List<int> Department { get; set; } = new();
        [JsonPropertyName("title")]
        public string Position { get; set; } = string.Empty;
    }
}
