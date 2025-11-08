namespace DingTalkDemo.Models
{
    public class SendMessageResult
    {
        public int Errcode { get; set; }
        public string Errmsg { get; set; } = string.Empty;
        public long TaskId { get; set; } 
    }
}
