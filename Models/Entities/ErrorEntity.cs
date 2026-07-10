using System;

namespace OddsParser.Models.Entities
{
    public class ErrorEntity
    {
        public int Id { get; set; }
        public int? EventId { get; set; }
        public string ErrorMessage { get; set; }
        public string StackTrace { get; set; }
        public DateTime Timestamp { get; set; }

        public EventEntity Event { get; set; }
    }
}