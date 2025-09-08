using Smartwyre.DeveloperTest.Types;

namespace Smartwyre.DeveloperTest.Services.Strategies;

/// <summary>
/// Strategy for calculating fixed rate rebates based on product price and volume
/// </summary>
public class FixedRateRebateStrategy : IIncentiveCalculationStrategy
{
    public bool CanHandle(IncentiveType incentiveType)
    {
        return incentiveType == IncentiveType.FixedRateRebate;
    }

    public CalculateRebateResult Calculate(CalculateRebateRequest request, Rebate rebate, Product product)
    {
        var result = new CalculateRebateResult();

        // Validate rebate exists
        if (rebate == null)
        {
            result.Success = false;
            return result;
        }

        // Validate product exists and supports this incentive type
        if (product == null || !product.SupportedIncentives.HasFlag(SupportedIncentiveType.FixedRateRebate))
        {
            result.Success = false;
            return result;
        }

        // Validate all required values are greater than zero
        if (rebate.Percentage <= 0 || product.Price <= 0 || request.Volume <= 0)
        {
            result.Success = false;
            return result;
        }

        // Calculate fixed rate rebate: product price × rebate percentage × volume
        result.Success = true;
        result.Amount = product.Price * rebate.Percentage * request.Volume;
        return result;
    }
}
