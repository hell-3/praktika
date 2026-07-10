namespace OddsParser.Models.DTOs
{
    public class SelectionDto
    {
        public int MobileColumnNum { get; set; }
        public int ColumnNum { get; set; }
        public int MB { get; set; }
        public long Id { get; set; }
        public string Name { get; set; }
        public int Result { get; set; }
        public double Price { get; set; }
        public int SelectionTypeId { get; set; }
        public bool IsActive { get; set; }
        public int IntSelectionId { get; set; }
        public bool? BD { get; set; }
    }
}