using Smartwyre.DeveloperTest.Types;

namespace Smartwyre.DeveloperTest.Data;

/// <summary>
/// Interface for rebate data access operations
/// </summary>
public interface IRebateDataStore
{
    /// <summary>
    /// Retrieves a rebate by its identifier
    /// </summary>
    /// <param name="rebateIdentifier">The rebate identifier</param>
    /// <returns>The rebate or null if not found</returns>
    Rebate GetRebate(string rebateIdentifier);

    /// <summary>
    /// Stores the result of a rebate calculation
    /// </summary>
    /// <param name="rebate">The rebate that was calculated</param>
    /// <param name="rebateAmount">The calculated rebate amount</param>
    void StoreCalculationResult(Rebate rebate, decimal rebateAmount);
}
