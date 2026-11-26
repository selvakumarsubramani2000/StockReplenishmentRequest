using System.Net.Http.Json;

namespace StockReplenishment.Web.Services;

public class ApiClient
{
    private readonly HttpClient _http;

    public ApiClient(HttpClient http)
    {
        _http = http;
    }

    public Task<RequestListResult?> GetRequestsAsync(string? status = null, string? priority = null,string? location = null, int page = 1, int pageSize = 10)
    {
        var query = $"api/requests?page={page}&pageSize={pageSize}";

        if (!string.IsNullOrEmpty(status)) query += $"&status={status}";
        if (!string.IsNullOrEmpty(priority)) query += $"&priority={priority}";
        if (!string.IsNullOrEmpty(location)) query += $"&location={location}";
        return _http.GetFromJsonAsync<RequestListResult>(query);
    }

    public Task<ReplenishmentRequestDto?> GetRequestAsync(int id) =>
        _http.GetFromJsonAsync<ReplenishmentRequestDto>($"api/requests/{id}");

    public Task<StockStatusDto?> GetStockStatusAsync(int id) =>
        _http.GetFromJsonAsync<StockStatusDto>($"api/requests/{id}/stock-status");

    public Task<HttpResponseMessage> CreateRequestAsync(object dto) =>
        _http.PostAsJsonAsync("api/requests", dto);

    public Task<HttpResponseMessage> SubmitRequestAsync(int id) =>
        _http.PostAsync($"api/requests/{id}/submit", null);

    public Task<HttpResponseMessage> ApproveRequestAsync(int id) =>
        _http.PostAsync($"api/requests/{id}/approve", null);

    public Task<HttpResponseMessage> RejectRequestAsync(int id, object dto) =>
        _http.PostAsJsonAsync($"api/requests/{id}/reject", dto);

    public Task<HttpResponseMessage> FulfillRequestAsync(int id, object dto) =>
        _http.PostAsJsonAsync($"api/requests/{id}/fulfill", dto);
}

public class RequestListResult
{
    public int Total { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
    public List<ReplenishmentRequestDto> Items { get; set; } = new();
}

public class ReplenishmentRequestDto
{
    public int Id { get; set; }
    public string StockLocation { get; set; } = "";
    public string Status { get; set; } = "";
    public string Priority { get; set; } = "";
    public string? RejectionReason { get; set; }
    public bool? StockAvailable { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? SubmittedAt { get; set; }
    public List<LineItemDto> LineItems { get; set; } = new();
}

public class LineItemDto
{
    public int Id { get; set; }
    public string ArticleNumber { get; set; } = "";
    public string Description { get; set; } = "";
    public int RequestedQuantity { get; set; }
    public int? FulfilledQuantity { get; set; }
}

public class StockStatusDto
{
    public bool? StockAvailable { get; set; }
    public bool IsPending { get; set; }
}