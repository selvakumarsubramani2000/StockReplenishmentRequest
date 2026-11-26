namespace StockReplenishment.Api.DTOs;

public class RejectRequestDto
{
    public string Reason { get; set; } = string.Empty;
}

public class FulfillLineItemDto
{
    public int LineItemId { get; set; }
    public int FulfilledQuantity { get; set; }
}

public class FulfillRequestDto
{
    public List<FulfillLineItemDto> Items { get; set; } = new();
}