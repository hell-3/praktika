namespace OddsParser.Models.Entities
{
    public class SelectionEntity
    {
        public int Id { get; set; }
        public long ExternalId { get; set; }
        public int MarketId { get; set; }
        public int MobileColumnNum { get; set; }
        public int ColumnNum { get; set; }
        public int MB { get; set; }
        public string Name { get; set; }
        public int Result { get; set; }
        public decimal Price { get; set; }
        public int SelectionTypeId { get; set; }
        public bool IsActive { get; set; }
        public int IntSelectionId { get; set; }
        public bool? BD { get; set; }

        public MarketEntity Market { get; set; }
    }
}