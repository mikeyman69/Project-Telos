using System;

namespace Project_Telos.Models
{
    public class CalenderItem
    {
        public string EventId { get; set; }
        public string Title { get; set; }
        public DateTime Start { get; set; }
        public DateTime End { get; set; }
        public string Location { get; set; }
        public string Description { get; set; }
        public bool IsAllDay { get; set; }
    }
}
