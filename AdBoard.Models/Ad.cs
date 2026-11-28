using System;
using System.Collections.Generic;

namespace ModelsSpace
{
    public enum AdStatus
    {
        Active = 0,
        Sold = 1,
        Deleted = 2,
        Blocked = 3
    }

    public class StatusRecord
    {
        public AdStatus Status { get; set; }
        public DateTime Date { get; set; }

        public StatusRecord()
        {
        }

        public StatusRecord(AdStatus status, DateTime date)
        {
            Status = status;
            Date = date;
        }
    }

    public class Ad
    {
        public int Id { get; set; }
        public int AuthorId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public int CategoryId { get; set; }
        public decimal Price { get; set; }
        public string City { get; set; }
        public string Phone { get; set; }
        public List<string> Photos { get; set; }
        public DateTime CreatedAt { get; set; }
        public AdStatus Status { get; set; }
        public int Views { get; set; }
        public List<StatusRecord> History { get; set; }

        public Ad()
        {
            Title = "";
            Description = "";
            City = "";
            Phone = "";
            Photos = new List<string>();
            History = new List<StatusRecord>();
        }
    }
}
