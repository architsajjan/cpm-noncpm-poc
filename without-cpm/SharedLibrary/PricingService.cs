using SharedLibrary.Models;

namespace SharedLibrary.Services;

/// <summary>
/// Implementation of pricing calculation logic.
/// </summary>
public class PricingService : IPricingService
{
    private const decimal TaxRate = 0.08m; // 8% tax rate

    public Order CalculatePricing(Order order)
    {
        // Calculate subtotal from items
        order.Subtotal = order.Items.Sum(item => item.LineTotal);

        // Calculate tax
        order.Tax = order.Subtotal * TaxRate;

        // Calculate total
        order.Total = order.Subtotal + order.Tax;

        return order;
    }
}

