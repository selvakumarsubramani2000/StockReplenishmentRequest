using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StockReplenishment.Api.Data;
using StockReplenishment.Api.DTOs;
using StockReplenishment.Api.Models;
using StockReplenishment.Api.Services;

namespace StockReplenishment.Api.Controllers;

[ApiController]
[Route("api/requests")]
public class ReplenishmentRequestsController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly IStockValidationService _stockService;
    private readonly IServiceScopeFactory _scopeFactory;
    public ReplenishmentRequestsController(AppDbContext db, IStockValidationService stockService, IServiceScopeFactory scopeFactory)
    {
        _db = db;
        _stockService = stockService;
        _scopeFactory = scopeFactory;
    }

    // GET /api/requests
    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery] string? status,
        [FromQuery] string? priority,
        [FromQuery] string? location,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10)
    {
        var query = _db.Requests.Include(r => r.LineItems).AsQueryable();

        if (!string.IsNullOrEmpty(status) && Enum.TryParse<RequestStatus>(status, true, out var s))
            query = query.Where(r => r.Status == s);

        if (!string.IsNullOrEmpty(priority) && Enum.TryParse<Priority>(priority, true, out var p))
            query = query.Where(r => r.Priority == p);

        if (!string.IsNullOrEmpty(location))
            query = query.Where(r => r.StockLocation.Contains(location));

        var total = await query.CountAsync();
        var items = await query
            .OrderByDescending(r => r.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return Ok(new
        {
            total,
            page,
            pageSize,
            items = items.Select(MapToDto)
        });
    }

    // GET /api/requests/{id}
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var request = await _db.Requests
            .Include(r => r.LineItems)
            .FirstOrDefaultAsync(r => r.Id == id);

        if (request is null) return NotFound();
        return Ok(MapToDto(request));
    }

    // GET /api/requests/{id}/stock-status
    [HttpGet("{id}/stock-status")]
    public async Task<IActionResult> GetStockStatus(int id)
    {
        var request = await _db.Requests.FindAsync(id);
        if (request is null) return NotFound();

        return Ok(new
        {
            stockAvailable = request.StockAvailable,
            isPending = request.StockAvailable is null
        });
    }

    // POST /api/requests
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateRequestDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.StockLocation))
            return BadRequest("Stock location is required.");

        if (dto.LineItems is null || dto.LineItems.Count == 0)
            return BadRequest("At least one line item is required.");

        if (!Enum.TryParse<Priority>(dto.Priority, true, out var priority))
            return BadRequest("Invalid priority. Use Low, Normal, or Urgent.");

        var request = new ReplenishmentRequest
        {
            StockLocation = dto.StockLocation,
            Priority = priority,
            Status = RequestStatus.Draft,
            LineItems = dto.LineItems.Select(i => new LineItem
            {
                ArticleNumber = i.ArticleNumber,
                Description = i.Description,
                RequestedQuantity = i.RequestedQuantity
            }).ToList()
        };

        _db.Requests.Add(request);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = request.Id }, MapToDto(request));
    }

    // POST /api/requests/{id}/submit
    [HttpPost("{id}/submit")]
    public async Task<IActionResult> Submit(int id)
    {
        var request = await _db.Requests
            .Include(r => r.LineItems)
            .FirstOrDefaultAsync(r => r.Id == id);

        if (request is null) return NotFound();
        if (request.Status != RequestStatus.Draft)
            return BadRequest("Only Draft requests can be submitted.");
        if (!request.LineItems.Any())
            return BadRequest("Cannot submit a request with no line items.");

        request.Status = RequestStatus.Submitted;
        request.SubmittedAt = DateTime.UtcNow;
        request.StockAvailable = null; // mark as pending
        await _db.SaveChangesAsync();

        // Fire-and-forget: run stock check in background, don't await it
        _ = Task.Run(async () =>
        {
            var result = await _stockService.CheckAvailabilityAsync(id);

            //_scopeFactory: singleton and outlives the HTTP request
            using var scope = _scopeFactory.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            var req = await db.Requests.FindAsync(id);
            if (req is not null)
            {
                req.StockAvailable = result;
                //Console.WriteLine($"-----req.StockAvailable={result}------");
                await db.SaveChangesAsync();
            }
        });

        return Accepted(new { message = "Request submitted. Stock check is running in the background." });
    }

    // POST /api/requests/{id}/approve
    [HttpPost("{id}/approve")]
    public async Task<IActionResult> Approve(int id)
    {
        var request = await _db.Requests.FindAsync(id);
        if (request is null) return NotFound();
        if (request.Status != RequestStatus.Submitted)
            return BadRequest("Only Submitted requests can be approved.");

        request.Status = RequestStatus.Approved;
        await _db.SaveChangesAsync();
        return Ok(MapToDto(request));
    }

    // POST /api/requests/{id}/reject
    [HttpPost("{id}/reject")]
    public async Task<IActionResult> Reject(int id, [FromBody] RejectRequestDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Reason))
            return BadRequest("A rejection reason is required.");

        var request = await _db.Requests.FindAsync(id);
        if (request is null) return NotFound();
        if (request.Status != RequestStatus.Submitted)
            return BadRequest("Only Submitted requests can be rejected.");

        request.Status = RequestStatus.Rejected;
        request.RejectionReason = dto.Reason;
        await _db.SaveChangesAsync();
        return Ok(MapToDto(request));
    }

    // POST /api/requests/{id}/fulfill
    [HttpPost("{id}/fulfill")]
    public async Task<IActionResult> Fulfill(int id, [FromBody] FulfillRequestDto dto)
    {
        var request = await _db.Requests
            .Include(r => r.LineItems)
            .FirstOrDefaultAsync(r => r.Id == id);

        if (request is null) return NotFound();
        if (request.Status != RequestStatus.Approved)
            return BadRequest("Only Approved requests can be fulfilled.");

        foreach (var item in dto.Items)
        {
            var lineItem = request.LineItems.FirstOrDefault(l => l.Id == item.LineItemId);
            if (lineItem is not null)
                lineItem.FulfilledQuantity = item.FulfilledQuantity;
        }

        request.Status = RequestStatus.Fulfilled;
        await _db.SaveChangesAsync();
        return Ok(MapToDto(request));
    }

    // ── Helper: map entity → DTO ─────────────────────────────
    private static ReplenishmentRequestDto MapToDto(ReplenishmentRequest r) => new()
    {
        Id = r.Id,
        StockLocation = r.StockLocation,
        Status = r.Status.ToString(),
        Priority = r.Priority.ToString(),
        RejectionReason = r.RejectionReason,
        StockAvailable = r.StockAvailable,
        CreatedAt = r.CreatedAt,
        SubmittedAt = r.SubmittedAt,
        LineItems = r.LineItems.Select(i => new LineItemDto
        {
            Id = i.Id,
            ArticleNumber = i.ArticleNumber,
            Description = i.Description,
            RequestedQuantity = i.RequestedQuantity,
            FulfilledQuantity = i.FulfilledQuantity
        }).ToList()
    };
}