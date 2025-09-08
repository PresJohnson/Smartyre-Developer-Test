using System;
using System.Collections.Generic;
using System.Linq;
using Smartwyre.DeveloperTest.Data;
using Smartwyre.DeveloperTest.Types;

namespace Smartwyre.DeveloperTest.Services;

/// <summary>
/// Service for calculating rebates using the strategy pattern
/// </summary>
public class RebateService : IRebateService
{
    private readonly IRebateDataStore _rebateDataStore;
    private readonly IProductDataStore _productDataStore;
    private readonly IEnumerable<IIncentiveCalculationStrategy> _strategies;

    /// <summary>
    /// Initializes a new instance of the RebateService
    /// </summary>
    /// <param name="rebateDataStore">The rebate data store</param>
    /// <param name="productDataStore">The product data store</param>
    /// <param name="strategies">The collection of incentive calculation strategies</param>
    public RebateService(
        IRebateDataStore rebateDataStore,
        IProductDataStore productDataStore,
        IEnumerable<IIncentiveCalculationStrategy> strategies)
    {
        _rebateDataStore = rebateDataStore ?? throw new ArgumentNullException(nameof(rebateDataStore));
        _productDataStore = productDataStore ?? throw new ArgumentNullException(nameof(productDataStore));
        _strategies = strategies ?? throw new ArgumentNullException(nameof(strategies));
    }

    /// <summary>
    /// Calculates a rebate based on the provided request
    /// </summary>
    /// <param name="request">The rebate calculation request</param>
    /// <returns>The calculation result</returns>
    public CalculateRebateResult Calculate(CalculateRebateRequest request)
    {
        if (request == null)
        {
            throw new ArgumentNullException(nameof(request));
        }

        // Retrieve rebate and product data
        var rebate = _rebateDataStore.GetRebate(request.RebateIdentifier);
        var product = _productDataStore.GetProduct(request.ProductIdentifier);

        // Find the appropriate strategy for the rebate's incentive type
        var strategy = _strategies.FirstOrDefault(s => s.CanHandle(rebate?.Incentive ?? IncentiveType.FixedCashAmount));
        
        if (strategy == null)
        {
            return new CalculateRebateResult { Success = false };
        }

        // Calculate the rebate using the selected strategy
        var result = strategy.Calculate(request, rebate, product);

        // Store the calculation result if successful
        if (result.Success)
        {
            _rebateDataStore.StoreCalculationResult(rebate, result.Amount);
        }

        return result;
    }
}
