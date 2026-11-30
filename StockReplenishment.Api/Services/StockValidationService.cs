namespace StockReplenishment.Api.Services;

public class StockValidationService : IStockValidationService
{
    public async Task<bool> CheckAvailabilityAsync(int requestId)
    {
        // Simulate a slow external service (10 to 15 seconds)
        var delay = Random.Shared.Next(5000, 10000);
        await Task.Delay(delay);

        // Simulate 80% chance stock is available
        return Random.Shared.NextDouble() > 0.2;
    }
}