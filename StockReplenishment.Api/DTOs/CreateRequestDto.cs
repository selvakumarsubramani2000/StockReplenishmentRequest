namespace StockReplenishment.Api.DTOs;

public class CreateLineItemDto
{
    public string ArticleNumber { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int RequestedQuantity { get; set; }
}

public class CreateRequestDto
{
    public string StockLocation { get; set; } = string.Empty;
    public string Priority { get; set; } = "Normal";
    public List<CreateLineItemDto> LineItems { get; set; } = new();
}