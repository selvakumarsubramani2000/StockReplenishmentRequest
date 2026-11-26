namespace StockReplenishment.Api.DTOs;

public class LineItemDto
{
    public int Id { get; set; }
    public string ArticleNumber { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int RequestedQuantity { get; set; }
    public int? FulfilledQuantity { get; set; }
}