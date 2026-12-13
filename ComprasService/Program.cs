using ComprasService.Clients;
using ComprasService.Data;
using ComprasService.Exceptions;
using ComprasService.Repositories;
using ComprasService.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException(
        "No database connection configured. Set ConnectionStrings__DefaultConnection.");

var inventoryServiceUrl = builder.Configuration["InventoryService:BaseUrl"]
    ?? throw new InvalidOperationException(
        "No inventory service URL configured. Set InventoryService__BaseUrl.");

builder.Services.AddDbContext<ComprasDbContext>(options => options.UseNpgsql(connectionString));

builder.Services.AddScoped<ICompraRepository, CompraRepository>();
builder.Services.AddScoped<IProveedorRepository, ProveedorRepository>();
builder.Services.AddScoped<IComprasService, ComprasService.Services.ComprasService>();

builder.Services.AddHttpClient<IInventoryClient, InventoryClient>(client =>
{
    client.BaseAddress = new Uri(inventoryServiceUrl);
});

builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ComprasDbContext>();
    await db.Database.MigrateAsync();
}

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseExceptionHandler();
app.MapControllers();

app.Run();
