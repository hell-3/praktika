using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace OddsParser.Models.DTOs
{
    public class EventDto
    {
        public long Id { get; set; }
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
        public List<MarketDto> Items { get; set; }
        public string Node { get; set; }
        public List<CompetitorDto> Competitors { get; set; }
        public bool IsLiveEvent { get; set; }

        [Required(ErrorMessage = "ISO is required")]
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
    }
}