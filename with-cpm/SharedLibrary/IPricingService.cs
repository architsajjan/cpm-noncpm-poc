using SharedLibrary.Models;

namespace SharedLibrary.Services;

/// <summary>
/// Service for calculating order pricing including tax.
/// </summary>
public interface IPricingService
{
    Order CalculatePricing(Order order);
}

