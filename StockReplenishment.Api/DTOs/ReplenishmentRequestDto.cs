namespace StockReplenishment.Api.DTOs;

public class ReplenishmentRequestDto
{
    public int Id { get; set; }
    public string StockLocation { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string Priority { get; set; } = string.Empty;
    public string? RejectionReason { get; set; }
    public bool? StockAvailable { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? SubmittedAt { get; set; }
    public List<LineItemDto> LineItems { get; set; } = new();
}