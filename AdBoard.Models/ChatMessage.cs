using System;

namespace ModelsSpace
{
    public class ChatMessage
    {
        public int Id { get; set; }
        public int AdId { get; set; }
        public int FromUserId { get; set; }
        public int ToUserId { get; set; }
        public string Text { get; set; }
        public DateTime SentAt { get; set; }
        public bool IsRead { get; set; }
    }
}
