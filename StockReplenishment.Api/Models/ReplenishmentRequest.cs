namespace StockReplenishment.Api.Models;

public class ReplenishmentRequest
{
    public int Id {get;set;}
    public string StockLocation {get;set;} = string.Empty;
    public RequestStatus Status {get;set;} = RequestStatus.Draft;
    public Priority Priority {get;set;} = Priority.Normal;
    public String? RejectionReason { get;set;}
    public bool? StockAvailable {get;set;}
    public DateTime CreatedAt {get;set;} = DateTime.UtcNow;
    public DateTime? SubmittedAt {get;set;}

    public ICollection<LineItem> LineItems { get; set; } = new List<LineItem>();

}