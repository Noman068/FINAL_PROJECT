namespace FP_BACKEND.Models.Domain
{
    public class Audit
    {
        public string Action { get; set; }
        public bool Status { get; set; }
        public DateTime Timestamp { get; set; }
        public string Details { get; set; }
        public string UserId { get; set; }
    }
}
