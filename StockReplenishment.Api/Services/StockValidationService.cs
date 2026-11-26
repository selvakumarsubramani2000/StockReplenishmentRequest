namespace StockReplenishment.Api.Services;

public class StockValidationService : IStockValidationService
{
    public async Task<bool> CheckAvailabilityAsync(int requestId)
    {
        // Simulate a slow external service (3 to 8 seconds)
        var delay = Random.Shared.Next(3000, 8000);
        await Task.Delay(delay);

        // Simulate 80% chance stock is available
        return Random.Shared.NextDouble() > 0.2;
    }
}