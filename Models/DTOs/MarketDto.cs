using System.Collections.Generic;

namespace OddsParser.Models.DTOs
{
    public class MarketDto
    {
        public long Id { get; set; }
        public string Name { get; set; }
        public string MarketTypeId { get; set; }
        public int OrgMarketTypeId { get; set; }
        public List<SelectionDto> Items { get; set; }
        public int ColumnCount { get; set; }
        public int Status { get; set; }
        public int SportMarketId { get; set; }
        public int MColumnCount { get; set; }
        public int Template { get; set; }
        public string ShortName { get; set; }
        public bool? BD { get; set; }
    }
}