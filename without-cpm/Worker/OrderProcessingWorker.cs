using SharedLibrary.Models;
using SharedLibrary.Services;
using SharedLibrary.Abstractions;

namespace Worker;

/// <summary>
/// Background worker that simulates order processing.
/// </summary>
public class OrderProcessingWorker : BackgroundService
{
    private readonly ILogger<OrderProcessingWorker> _logger;
    private readonly IPricingService _pricingService;
    private readonly ILoggerAdapter _loggerAdapter;

    public OrderProcessingWorker(
        ILogger<OrderProcessingWorker> logger,
        IPricingService pricingService,
        ILoggerAdapter loggerAdapter)
    {
        _logger = logger;
        _pricingService = pricingService;
        _loggerAdapter = loggerAdapter;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _loggerAdapter.LogInformation("Order Processing Worker started");

        while (!stoppingToken.IsCancellationRequested)
        {
            // Simulate processing orders
            var order = CreateSampleOrder();
            _loggerAdapter.LogInformation($"Processing order: {order.Id}");

            // Simulate processing delay
            await Task.Delay(5000, stoppingToken);

            order.Status = OrderStatus.Processing;
            _loggerAdapter.LogInformation($"Order {order.Id} status updated to Processing");

            await Task.Delay(2000, stoppingToken);

            order.Status = OrderStatus.Completed;
            _loggerAdapter.LogInformation($"Order {order.Id} completed successfully. Total: {order.Total:C}");

            await Task.Delay(10000, stoppingToken); // Wait 10 seconds before next cycle
        }
    }

    private Order CreateSampleOrder()
    {
        var order = new Order
        {
            Id = Guid.NewGuid().ToString(),
            CustomerId = $"CUST-{Random.Shared.Next(1000, 9999)}",
            CreatedAt = DateTime.UtcNow,
            Status = OrderStatus.Pending,
            Items = new List<OrderItem>
            {
                new OrderItem
                {
                    ProductId = "PROD-001",
                    ProductName = "Sample Product A",
                    Quantity = Random.Shared.Next(1, 5),
                    UnitPrice = 29.99m
                },
                new OrderItem
                {
                    ProductId = "PROD-002",
                    ProductName = "Sample Product B",
                    Quantity = Random.Shared.Next(1, 3),
                    UnitPrice = 49.99m
                }
            }
        };

        // Calculate line totals
        foreach (var item in order.Items)
        {
            item.LineTotal = item.Quantity * item.UnitPrice;
        }

        // Calculate pricing
        return _pricingService.CalculatePricing(order);
    }
}

