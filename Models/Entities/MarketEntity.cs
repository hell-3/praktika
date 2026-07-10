using System.Collections.Generic;

namespace OddsParser.Models.Entities
{
    public class MarketEntity
    {
        public int Id { get; set; }
        public long ExternalId { get; set; }
        public int EventId { get; set; }
        public string Name { get; set; }
        public string MarketTypeId { get; set; }
        public int OrgMarketTypeId { get; set; }
        public int ColumnCount { get; set; }
        public int Status { get; set; }
        public int SportMarketId { get; set; }
        public int MColumnCount { get; set; }
        public int Template { get; set; }
        public string ShortName { get; set; }
        public bool? BD { get; set; }

        public EventEntity Event { get; set; }
        public List<SelectionEntity> Selections { get; set; } = new();
    }
}