using Smartwyre.DeveloperTest.Types;

namespace Smartwyre.DeveloperTest.Data;

/// <summary>
/// Implementation of rebate data store for database operations
/// </summary>
public class RebateDataStore : IRebateDataStore
{
    public Rebate GetRebate(string rebateIdentifier)
    {
        // Access database to retrieve rebate, code removed for brevity 
        // In a real implementation, this would query the database
        return new Rebate();
    }

    public void StoreCalculationResult(Rebate rebate, decimal rebateAmount)
    {
        // Update rebate calculation in database, code removed for brevity
        // In a real implementation, this would store the calculation result
    }
}
