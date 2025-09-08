using Smartwyre.DeveloperTest.Types;

namespace Smartwyre.DeveloperTest.Services;

/// <summary>
/// Strategy interface for calculating different types of incentives
/// </summary>
public interface IIncentiveCalculationStrategy
{
    /// <summary>
    /// Determines if this strategy can handle the given incentive type
    /// </summary>
    /// <param name="incentiveType">The incentive type to check</param>
    /// <returns>True if this strategy can handle the incentive type</returns>
    bool CanHandle(IncentiveType incentiveType);

    /// <summary>
    /// Calculates the rebate amount for the given request
    /// </summary>
    /// <param name="request">The rebate calculation request</param>
    /// <param name="rebate">The rebate configuration</param>
    /// <param name="product">The product details</param>
    /// <returns>The calculation result</returns>
    CalculateRebateResult Calculate(CalculateRebateRequest request, Rebate rebate, Product product);
}
