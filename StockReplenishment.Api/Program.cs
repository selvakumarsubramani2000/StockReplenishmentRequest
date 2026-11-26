using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;  
using StockReplenishment.Api.Data;
using StockReplenishment.Api.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

builder.Services.AddScoped<IStockValidationService, StockValidationService>(); 

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseInMemoryDatabase("StockReplenishmentDb")
);

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowBlazor", policy =>
    {
        policy.SetIsOriginAllowed(origin =>
                       new Uri(origin).Host == "localhost")
        .AllowAnyHeader()
        .AllowAnyMethod();
    });
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    DataSeeder.Seed(db);
}

 app.UseHttpsRedirection();
 app.UseCors("AllowBlazor");
 app.MapControllers();

app.Run();

