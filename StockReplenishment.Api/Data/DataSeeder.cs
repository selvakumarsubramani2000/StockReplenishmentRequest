using StockReplenishment.Api.Models;

namespace StockReplenishment.Api.Data;

public static class DataSeeder
{
    public static void Seed(AppDbContext context)
    {
        if (context.Requests.Any()) return; // don't seed twice

        var requests = new List<ReplenishmentRequest>
        {
            new ReplenishmentRequest
            {
                StockLocation = "Line-A / Station-3",
                Status = RequestStatus.Approved,
                Priority = Priority.Normal,
                StockAvailable = false,
                CreatedAt = DateTime.UtcNow.AddDays(-1),
                LineItems = new List<LineItem>
                {
                    new LineItem { ArticleNumber = "ART-001", Description = "Bolt M8x20", RequestedQuantity = 500 },
                    new LineItem { ArticleNumber = "ART-002", Description = "Washer M8", RequestedQuantity = 500 }
                }
            },
            new ReplenishmentRequest
            {
                StockLocation = "Line-B / Station-1",
                Status = RequestStatus.Submitted,
                Priority = Priority.Urgent,
                StockAvailable = true,  
                CreatedAt = DateTime.UtcNow.AddDays(-2),
                SubmittedAt = DateTime.UtcNow.AddHours(-1),
                LineItems = new List<LineItem>
                {
                    new LineItem { ArticleNumber = "ART-010", Description = "Bearing 6205", RequestedQuantity = 50 }
                }
            },
            new ReplenishmentRequest
            {
                StockLocation = "Line-A / Station-1",
                Status = RequestStatus.Submitted,
                Priority = Priority.Normal,
                StockAvailable = true,  // stock check passed
                CreatedAt = DateTime.UtcNow.AddDays(-3),
                SubmittedAt = DateTime.UtcNow.AddDays(-2),
                LineItems = new List<LineItem>
                {
                    new LineItem { ArticleNumber = "ART-020", Description = "Lubricant 5L", RequestedQuantity = 10 }
                }
            },
            new ReplenishmentRequest
            {
                StockLocation = "Line-C / Station-2",
                Status = RequestStatus.Approved,
                Priority = Priority.Low,
                StockAvailable = true,
                CreatedAt = DateTime.UtcNow.AddDays(-5),
                SubmittedAt = DateTime.UtcNow.AddDays(-4),
                LineItems = new List<LineItem>
                {
                    new LineItem { ArticleNumber = "ART-030", Description = "Safety Gloves L", RequestedQuantity = 20 },
                    new LineItem { ArticleNumber = "ART-031", Description = "Safety Gloves XL", RequestedQuantity = 10 }
                }
            },
            new ReplenishmentRequest
            {
                StockLocation = "Line-B / Station-3",
                Status = RequestStatus.Rejected,
                Priority = Priority.Normal,
                StockAvailable = false,
                RejectionReason = "Stock unavailable — please resubmit next week.",
                CreatedAt = DateTime.UtcNow.AddDays(-7),
                SubmittedAt = DateTime.UtcNow.AddDays(-6),
                LineItems = new List<LineItem>
                {
                    new LineItem { ArticleNumber = "ART-040", Description = "O-Ring 50mm", RequestedQuantity = 200 }
                }
            },
            new ReplenishmentRequest
            {
                StockLocation = "Line-A / Station-2",
                Status = RequestStatus.Fulfilled,
                Priority = Priority.Urgent,
                StockAvailable = true,
                CreatedAt = DateTime.UtcNow.AddDays(-10),
                SubmittedAt = DateTime.UtcNow.AddDays(-9),
                LineItems = new List<LineItem>
                {
                    new LineItem { ArticleNumber = "ART-050", Description = "Hydraulic Hose 1m", RequestedQuantity = 15, FulfilledQuantity = 15 },
                    new LineItem { ArticleNumber = "ART-051", Description = "Hose Clamp", RequestedQuantity = 30, FulfilledQuantity = 28 }
                }
            }
        };

        context.Requests.AddRange(requests);
        context.SaveChanges();
    }
}