using System;
using System.Collections.Generic;

namespace OddsParser.Models.Entities
{
    public class EventEntity
    {
        public int Id { get; set; }
        public long ExternalId { get; set; }
        public int SportId { get; set; }
        public int SportTypeId { get; set; }
        public string SportName { get; set; }
        public string SportIcon { get; set; }
        public int CategoryId { get; set; }
        public string CategoryName { get; set; }
        public int ChampId { get; set; }
        public string ChampName { get; set; }
        public string Name { get; set; }
        public DateTime EventDate { get; set; }
        public int? EventCode { get; set; }
        public int Status { get; set; }
        public string ExtId { get; set; }
        public bool IsPromo { get; set; }
        public bool IsLiveStream { get; set; }
        public int EventType { get; set; }
        public string Node { get; set; }
        public bool IsLiveEvent { get; set; }
        public string ISO { get; set; }
        public int CompetitorsCount { get; set; }
        public int CategoryOrder { get; set; }
        public bool IsParlay { get; set; }
        public bool? BD { get; set; }
        public bool IsVirtual { get; set; }
        public bool IsLiveBooked { get; set; }
        public bool IsSafe { get; set; }
        public int DbId { get; set; }
        public int SelectionsCount { get; set; }
        public int MarketsCount { get; set; }

        public List<MarketEntity> Markets { get; set; } = new();
        public List<CompetitorEntity> Competitors { get; set; } = new();
    }
}