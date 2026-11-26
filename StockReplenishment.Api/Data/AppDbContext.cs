using Microsoft.EntityFrameworkCore;
using StockReplenishment.Api.Models;

namespace StockReplenishment.Api.Data;


public class AppDbContext : DbContext
{ 
    public AppDbContext(DbContextOptions<AppDbContext> options):  base(options) { }
    public DbSet<ReplenishmentRequest> Requests => Set<ReplenishmentRequest>();
    public DbSet<LineItem> LineItems => Set<LineItem>();
}