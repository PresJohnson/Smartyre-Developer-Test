using Smartwyre.DeveloperTest.Types;

namespace Smartwyre.DeveloperTest.Data;

/// <summary>
/// Interface for product data access operations
/// </summary>
public interface IProductDataStore
{
    /// <summary>
    /// Retrieves a product by its identifier
    /// </summary>
    /// <param name="productIdentifier">The product identifier</param>
    /// <returns>The product or null if not found</returns>
    Product GetProduct(string productIdentifier);
}
