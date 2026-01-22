using SharedLibrary.Models;
using SharedLibrary.Services;
using SharedLibrary;
using SharedLibrary.Abstractions;

var builder = WebApplication.CreateBuilder(args);

// Add services
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddSingleton<IPricingService, PricingService>();
builder.Services.AddSingleton<ILoggerAdapter, LoggerAdapter>();

var app = builder.Build();

// Configure pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();

// In-memory storage for demo purposes
var orders = new Dictionary<string, Order>();

// Endpoints
app.MapPost("/api/orders", (Order order, IPricingService pricingService, ILoggerAdapter logger) =>
{
    logger.LogInformation($"Creating order for customer: {order.CustomerId}");
    
    order.Id = Guid.NewGuid().ToString();
    order.CreatedAt = DateTime.UtcNow;
    order.Status = OrderStatus.Pending;
    
    // Calculate line totals
    foreach (var item in order.Items)
    {
        item.LineTotal = item.Quantity * item.UnitPrice;
    }
    
    // Calculate pricing
    order = pricingService.CalculatePricing(order);
    
    orders[order.Id] = order;
    
    logger.LogInformation($"Order {order.Id} created with total: {order.Total:C}");
    
    return Results.Created($"/api/orders/{order.Id}", order);
})
.WithName("CreateOrder");

app.MapGet("/api/orders/{id}", (string id, ILoggerAdapter logger) =>
{
    logger.LogInformation($"Retrieving order: {id}");
    
    if (orders.TryGetValue(id, out var order))
    {
        return Results.Ok(order);
    }
    
    logger.LogWarning($"Order {id} not found");
    return Results.NotFound();
})
.WithName("GetOrder");

app.MapGet("/api/orders", (ILoggerAdapter logger) =>
{
    logger.LogInformation("Retrieving all orders");
    return Results.Ok(orders.Values);
})
.WithName("GetAllOrders");

app.Run();

