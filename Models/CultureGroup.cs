using OddsParser.Models.DTOs;

namespace OddsParser.Models
{
    public class CultureGroup
    {
        public string CultureName { get; set; }
        public List<EventDto> Events { get; set; } = new();
    }
}