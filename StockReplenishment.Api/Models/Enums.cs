namespace StockReplenishment.Api.Models;

public enum RequestStatus
{
    Draft,
    Submitted,
    Approved,
    Rejected,
    Fulfilled
}

public enum Priority
{
    Low,
    Normal,
    Urgent
}