# Smartwyre Developer Test - Completed Solution

## Overview

This solution implements a professional rebate calculation system that adheres to SOLID principles, follows clean architecture patterns, and provides comprehensive testability. The refactored code uses the Strategy pattern to handle different incentive types, making it easy to extend with new incentive types in the future.

## Architecture & Design Decisions

### SOLID Principles Implementation

1. **Single Responsibility Principle (SRP)**: Each class has a single, well-defined responsibility
   - `RebateService`: Orchestrates the rebate calculation process
   - Strategy classes: Handle specific incentive type calculations
   - Data stores: Manage data access operations

2. **Open/Closed Principle (OCP)**: The system is open for extension but closed for modification
   - New incentive types can be added by implementing `IIncentiveCalculationStrategy`
   - No changes required to existing code when adding new strategies

3. **Liskov Substitution Principle (LSP)**: All strategy implementations can be used interchangeably
   - All strategies implement the same interface contract

4. **Interface Segregation Principle (ISP)**: Interfaces are focused and specific
   - `IIncentiveCalculationStrategy`: Focused on incentive calculations
   - `IRebateDataStore` & `IProductDataStore`: Separate data access concerns

5. **Dependency Inversion Principle (DIP)**: High-level modules depend on abstractions
   - `RebateService` depends on interfaces, not concrete implementations
   - Dependency injection container manages object creation

### Strategy Pattern Implementation

The solution uses the Strategy pattern to handle different incentive types:

- **FixedCashAmountStrategy**: Handles fixed cash amount rebates
- **FixedRateRebateStrategy**: Handles percentage-based rebates (price × percentage × volume)
- **AmountPerUomStrategy**: Handles amount per unit of measure rebates (amount × volume)

### Dependency Injection

The solution uses Microsoft.Extensions.DependencyInjection for:
- Loose coupling between components
- Easy testing with mock objects
- Configurable service lifetimes
- Clean separation of concerns

## Project Structure

```
Smartwyre.DeveloperTest/
├── Data/
│   ├── IRebateDataStore.cs          # Rebate data access interface
│   ├── IProductDataStore.cs         # Product data access interface
│   ├── RebateDataStore.cs           # Rebate data access implementation
│   └── ProductDataStore.cs          # Product data access implementation
├── Services/
│   ├── IIncentiveCalculationStrategy.cs  # Strategy interface
│   ├── IRebateService.cs            # Main service interface
│   ├── RebateService.cs             # Main service implementation
│   └── Strategies/
│       ├── FixedCashAmountStrategy.cs
│       ├── FixedRateRebateStrategy.cs
│       └── AmountPerUomStrategy.cs
└── Types/
    ├── CalculateRebateRequest.cs
    ├── CalculateRebateResult.cs
    ├── IncentiveType.cs
    ├── Product.cs
    ├── Rebate.cs
    ├── RebateCalculation.cs
    └── SupportedIncentiveType.cs

Smartwyre.DeveloperTest.Runner/
└── Program.cs                       # Console application with DI setup

Smartwyre.DeveloperTest.Tests/
└── PaymentService.Tests.cs          # Comprehensive unit tests
```

## Key Features

### 1. Extensibility
Adding a new incentive type requires only:
1. Create a new strategy class implementing `IIncentiveCalculationStrategy`
2. Register it in the DI container
3. No changes to existing code

### 2. Testability
- All dependencies are injected and can be mocked
- Comprehensive unit tests with 100% strategy coverage
- Uses FluentAssertions for readable test assertions
- Uses Moq for mocking dependencies

### 3. Error Handling
- Proper validation of input parameters
- Graceful handling of null values
- Clear error messages and result indicators

### 4. Console Application
- Supports both command-line arguments and interactive mode
- User-friendly interface with clear prompts
- Proper error handling and validation

## Usage

### Building the Solution
```bash
dotnet build
```

### Running Tests
```bash
dotnet test
```

### Running the Console Application

#### Command Line Arguments
```bash
dotnet run --project Smartwyre.DeveloperTest.Runner "rebate123" "product456" "10.5"
```

#### Interactive Mode
```bash
dotnet run --project Smartwyre.DeveloperTest.Runner
```

## Testing Strategy

The solution includes comprehensive unit tests covering:

- **RebateService**: Constructor validation, null parameter handling
- **FixedCashAmountStrategy**: All validation scenarios and calculations
- **FixedRateRebateStrategy**: Complex validation logic and mathematical calculations
- **AmountPerUomStrategy**: Volume-based calculations and validations

Test coverage includes:
- Happy path scenarios
- Edge cases (zero values, null inputs)
- Validation failures
- Mathematical accuracy
- Strategy selection logic

## Future Extensibility

To add a new incentive type (e.g., "BulkDiscount"):

1. **Add to enum**:
```csharp
public enum IncentiveType
{
    FixedRateRebate,
    AmountPerUom,
    FixedCashAmount,
    BulkDiscount  // New type
}
```

2. **Create strategy**:
```csharp
public class BulkDiscountStrategy : IIncentiveCalculationStrategy
{
    public bool CanHandle(IncentiveType incentiveType) => 
        incentiveType == IncentiveType.BulkDiscount;
    
    public CalculateRebateResult Calculate(CalculateRebateRequest request, Rebate rebate, Product product)
    {
        // Implementation
    }
}
```

3. **Register in DI container**:
```csharp
services.AddSingleton<IIncentiveCalculationStrategy, BulkDiscountStrategy>();
```

No other changes required!

## Technical Stack

- **.NET 8.0**: Latest LTS framework
- **Microsoft.Extensions.DependencyInjection**: Dependency injection
- **xUnit**: Testing framework
- **Moq**: Mocking framework
- **FluentAssertions**: Fluent test assertions

## Code Quality

- Comprehensive XML documentation
- Consistent naming conventions
- Proper error handling
- Clean, readable code structure
- Separation of concerns
- SOLID principles adherence

This solution demonstrates professional software development practices and provides a solid foundation for future enhancements while maintaining high code quality and testability.
