using Smartwyre.DeveloperTest.Types;

namespace Smartwyre.DeveloperTest.Services.Strategies;

/// <summary>
/// Strategy for calculating amount per unit of measure rebates
/// </summary>
public class AmountPerUomStrategy : IIncentiveCalculationStrategy
{
    public bool CanHandle(IncentiveType incentiveType)
    {
        return incentiveType == IncentiveType.AmountPerUom;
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
        if (product == null || !product.SupportedIncentives.HasFlag(SupportedIncentiveType.AmountPerUom))
        {
            result.Success = false;
            return result;
        }

        // Validate required values are greater than zero
        if (rebate.Amount <= 0 || request.Volume <= 0)
        {
            result.Success = false;
            return result;
        }

        // Calculate amount per UOM rebate: rebate amount × volume
        result.Success = true;
        result.Amount = rebate.Amount * request.Volume;
        return result;
    }
}
