using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using NSubstitute;
using NUnit.Framework;
using StockReplenishment.Api.Controllers;
using StockReplenishment.Api.Data;
using StockReplenishment.Api.DTOs;
using StockReplenishment.Api.Models;
using StockReplenishment.Api.Services;

namespace StockReplenishment.Tests;

[TestFixture]
public class ReplenishmentRequestTests
{
    private AppDbContext _db = null!;
    private IStockValidationService _stockService = null!;
    private IServiceScopeFactory _scopeFactory = null!;
    private ReplenishmentRequestsController _controller = null!;

    [SetUp]
    public void SetUp()
    {
        // Fresh in-memory database for each test
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        _db = new AppDbContext(options);
        _stockService = Substitute.For<IStockValidationService>();
        _scopeFactory = Substitute.For<IServiceScopeFactory>();
        _controller = new ReplenishmentRequestsController(_db, _stockService, _scopeFactory);
    }

    [TearDown]
    public void TearDown() => _db.Dispose();

    // ── Helper ────────────────────────────────────────────────
    private async Task<ReplenishmentRequest> CreateDraftAsync(
        Priority priority = Priority.Normal)
    {
        var request = new ReplenishmentRequest
        {
            StockLocation = "Line-A / Station-1",
            Priority = priority,
            Status = RequestStatus.Draft,
            LineItems = new List<LineItem>
            {
                new LineItem { ArticleNumber = "ART-001", Description = "Bolt", RequestedQuantity = 100 }
            }
        };
        _db.Requests.Add(request);
        await _db.SaveChangesAsync();
        return request;
    }

    // ── Test 1: Create a request ──────────────────────────────
    [Test]
    public async Task Create_ValidRequest_ReturnsCreated()
    {
        var dto = new CreateRequestDto
        {
            StockLocation = "Line-B / Station-2",
            Priority = "Normal",
            LineItems = new List<CreateLineItemDto>
            {
                new CreateLineItemDto { ArticleNumber = "ART-010", Description = "Washer", RequestedQuantity = 50 }
            }
        };

        var result = await _controller.Create(dto);

        Assert.That(result, Is.InstanceOf<CreatedAtActionResult>());
        var created = (CreatedAtActionResult)result;
        Assert.That(created.StatusCode, Is.EqualTo(201));
    }

    // ── Test 2: Cannot submit empty request ───────────────────
    [Test]
    public async Task Submit_RequestWithNoLineItems_ReturnsBadRequest()
    {
        var request = new ReplenishmentRequest
        {
            StockLocation = "Line-A / Station-1",
            Status = RequestStatus.Draft,
            LineItems = new List<LineItem>()   // empty!
        };
        _db.Requests.Add(request);
        await _db.SaveChangesAsync();

        var result = await _controller.Submit(request.Id);

        Assert.That(result, Is.InstanceOf<BadRequestObjectResult>());
    }

    // ── Test 3: Can only approve Submitted requests ───────────
    [Test]
    public async Task Approve_DraftRequest_ReturnsBadRequest()
    {
        var request = await CreateDraftAsync();

        var result = await _controller.Approve(request.Id);

        Assert.That(result, Is.InstanceOf<BadRequestObjectResult>());
    }

    // ── Test 4: Reject requires a reason ─────────────────────
    [Test]
    public async Task Reject_WithoutReason_ReturnsBadRequest()
    {
        var request = await CreateDraftAsync();
        request.Status = RequestStatus.Submitted;
        await _db.SaveChangesAsync();

        var result = await _controller.Reject(request.Id,
            new RejectRequestDto { Reason = "" });  // empty reason!

        Assert.That(result, Is.InstanceOf<BadRequestObjectResult>());
    }

    // ── Test 5: Reject with reason succeeds ──────────────────
    [Test]
    public async Task Reject_SubmittedRequest_WithReason_Succeeds()
    {
        var request = await CreateDraftAsync();
        request.Status = RequestStatus.Submitted;
        await _db.SaveChangesAsync();

        var result = await _controller.Reject(request.Id,
            new RejectRequestDto { Reason = "Out of budget." });

        Assert.That(result, Is.InstanceOf<OkObjectResult>());

        var updated = await _db.Requests.FindAsync(request.Id);
        Assert.That(updated!.Status, Is.EqualTo(RequestStatus.Rejected));
        Assert.That(updated.RejectionReason, Is.EqualTo("Out of budget."));
    }

    // ── Test 6: Cannot fulfill a non-approved request ─────────
    [Test]
    public async Task Fulfill_SubmittedRequest_ReturnsBadRequest()
    {
        var request = await CreateDraftAsync();
        request.Status = RequestStatus.Submitted;
        await _db.SaveChangesAsync();

        var result = await _controller.Fulfill(request.Id,
            new FulfillRequestDto { Items = new() });

        Assert.That(result, Is.InstanceOf<BadRequestObjectResult>());
    }

    // ── Test 7: Get non-existent request returns 404 ─────────
    [Test]
    public async Task GetById_NonExistentId_ReturnsNotFound()
    {
        var result = await _controller.GetById(9999);

        Assert.That(result, Is.InstanceOf<NotFoundResult>());
    }

    // ── Test 8: Stock service is mocked correctly ─────────────
    [Test]
    public async Task StockValidation_MockReturnsTrue_IsCalledOnce()
    {
        _stockService.CheckAvailabilityAsync(Arg.Any<int>())
                     .Returns(Task.FromResult(true));

        var result = await _stockService.CheckAvailabilityAsync(1);

        Assert.That(result, Is.True);
        await _stockService.Received(1).CheckAvailabilityAsync(1);
    }
}