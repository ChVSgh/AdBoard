using System;

namespace ModelsSpace
{
    public enum ComplaintStatus
    {
        New = 0,
        Accepted = 1,
        Rejected = 2
    }

    public class Complaint
    {
        public int Id { get; set; }
        public int AdId { get; set; }
        public int FromUserId { get; set; }
        public string Reason { get; set; }
        public string Comment { get; set; }
        public DateTime CreatedAt { get; set; }
        public ComplaintStatus Status { get; set; }
        public string Resolution { get; set; }
    }
}
