namespace StockReplenishment.Api.Models
{
    public class LineItem
    {

        public int Id { get; set; }
        public int RequestID { get; set; }
        public string ArticleNumber { get; set; }= string.Empty;
        public string Description  { get; set; }=string.Empty;
        public int RequestedQuantity { get; set; }
        public int? FulfilledQuantity { get; set; }

        public ReplenishmentRequest RequestedRequest { get; set; } = null!;
    }
}
