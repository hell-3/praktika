namespace OddsParser.Models.Entities
{
    public class CompetitorEntity
    {
        public int Id { get; set; }
        public int ExternalId { get; set; }
        public int EventId { get; set; }
        public string Name { get; set; }
        public int Order { get; set; }

        public EventEntity Event { get; set; }
    }
}