namespace StockReplenishment.Api.Services;

public interface IStockValidationService
{
    Task<bool> CheckAvailabilityAsync(int requestId);
}