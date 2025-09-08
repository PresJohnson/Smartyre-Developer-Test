using Smartwyre.DeveloperTest.Types;

namespace Smartwyre.DeveloperTest.Services.Strategies;

/// <summary>
/// Strategy for calculating fixed cash amount rebates
/// </summary>
public class FixedCashAmountStrategy : IIncentiveCalculationStrategy
{
    public bool CanHandle(IncentiveType incentiveType)
    {
        return incentiveType == IncentiveType.FixedCashAmount;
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

        // Validate product supports this incentive type
        if (product == null || !product.SupportedIncentives.HasFlag(SupportedIncentiveType.FixedCashAmount))
        {
            result.Success = false;
            return result;
        }

        // Validate rebate amount is greater than zero
        if (rebate.Amount <= 0)
        {
            result.Success = false;
            return result;
        }

        // Calculate fixed cash amount rebate
        result.Success = true;
        result.Amount = rebate.Amount;
        return result;
    }
}
