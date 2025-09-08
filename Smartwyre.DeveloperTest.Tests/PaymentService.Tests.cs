using System;
using System.Collections.Generic;
using FluentAssertions;
using Moq;
using Smartwyre.DeveloperTest.Data;
using Smartwyre.DeveloperTest.Services;
using Smartwyre.DeveloperTest.Services.Strategies;
using Smartwyre.DeveloperTest.Types;
using Xunit;

namespace Smartwyre.DeveloperTest.Tests;

public class RebateServiceTests
{
    private readonly Mock<IRebateDataStore> _mockRebateDataStore;
    private readonly Mock<IProductDataStore> _mockProductDataStore;
    private readonly List<IIncentiveCalculationStrategy> _strategies;
    private readonly RebateService _rebateService;

    public RebateServiceTests()
    {
        _mockRebateDataStore = new Mock<IRebateDataStore>();
        _mockProductDataStore = new Mock<IProductDataStore>();
        _strategies = new List<IIncentiveCalculationStrategy>
        {
            new FixedCashAmountStrategy(),
            new FixedRateRebateStrategy(),
            new AmountPerUomStrategy()
        };
        _rebateService = new RebateService(_mockRebateDataStore.Object, _mockProductDataStore.Object, _strategies);
    }

    [Fact]
    public void Calculate_WithNullRequest_ShouldThrowArgumentNullException()
    {
        // Act & Assert
        Assert.Throws<ArgumentNullException>(() => _rebateService.Calculate(null));
    }

    [Fact]
    public void Calculate_WithNullRebateDataStore_ShouldThrowArgumentNullException()
    {
        // Act & Assert
        Assert.Throws<ArgumentNullException>(() => new RebateService(null, _mockProductDataStore.Object, _strategies));
    }

    [Fact]
    public void Calculate_WithNullProductDataStore_ShouldThrowArgumentNullException()
    {
        // Act & Assert
        Assert.Throws<ArgumentNullException>(() => new RebateService(_mockRebateDataStore.Object, null, _strategies));
    }

    [Fact]
    public void Calculate_WithNullStrategies_ShouldThrowArgumentNullException()
    {
        // Act & Assert
        Assert.Throws<ArgumentNullException>(() => new RebateService(_mockRebateDataStore.Object, _mockProductDataStore.Object, null));
    }

    [Fact]
    public void Calculate_WithValidFixedCashAmount_ShouldReturnSuccess()
    {
        // Arrange
        var request = new CalculateRebateRequest
        {
            RebateIdentifier = "rebate123",
            ProductIdentifier = "product456",
            Volume = 10
        };

        var rebate = new Rebate
        {
            Identifier = "rebate123",
            Incentive = IncentiveType.FixedCashAmount,
            Amount = 100m
        };

        var product = new Product
        {
            Identifier = "product456",
            SupportedIncentives = SupportedIncentiveType.FixedCashAmount
        };

        _mockRebateDataStore.Setup(x => x.GetRebate("rebate123")).Returns(rebate);
        _mockProductDataStore.Setup(x => x.GetProduct("product456")).Returns(product);

        // Act
        var result = _rebateService.Calculate(request);

        // Assert
        result.Success.Should().BeTrue();
        result.Amount.Should().Be(100m);
        _mockRebateDataStore.Verify(x => x.StoreCalculationResult(rebate, 100m), Times.Once);
    }

    [Fact]
    public void Calculate_WithValidFixedRateRebate_ShouldReturnSuccess()
    {
        // Arrange
        var request = new CalculateRebateRequest
        {
            RebateIdentifier = "rebate123",
            ProductIdentifier = "product456",
            Volume = 10
        };

        var rebate = new Rebate
        {
            Identifier = "rebate123",
            Incentive = IncentiveType.FixedRateRebate,
            Percentage = 0.1m
        };

        var product = new Product
        {
            Identifier = "product456",
            Price = 100m,
            SupportedIncentives = SupportedIncentiveType.FixedRateRebate
        };

        _mockRebateDataStore.Setup(x => x.GetRebate("rebate123")).Returns(rebate);
        _mockProductDataStore.Setup(x => x.GetProduct("product456")).Returns(product);

        // Act
        var result = _rebateService.Calculate(request);

        // Assert
        result.Success.Should().BeTrue();
        result.Amount.Should().Be(100m); // 100 * 0.1 * 10
        _mockRebateDataStore.Verify(x => x.StoreCalculationResult(rebate, 100m), Times.Once);
    }

    [Fact]
    public void Calculate_WithValidAmountPerUom_ShouldReturnSuccess()
    {
        // Arrange
        var request = new CalculateRebateRequest
        {
            RebateIdentifier = "rebate123",
            ProductIdentifier = "product456",
            Volume = 5
        };

        var rebate = new Rebate
        {
            Identifier = "rebate123",
            Incentive = IncentiveType.AmountPerUom,
            Amount = 20m
        };

        var product = new Product
        {
            Identifier = "product456",
            SupportedIncentives = SupportedIncentiveType.AmountPerUom
        };

        _mockRebateDataStore.Setup(x => x.GetRebate("rebate123")).Returns(rebate);
        _mockProductDataStore.Setup(x => x.GetProduct("product456")).Returns(product);

        // Act
        var result = _rebateService.Calculate(request);

        // Assert
        result.Success.Should().BeTrue();
        result.Amount.Should().Be(100m); // 20 * 5
        _mockRebateDataStore.Verify(x => x.StoreCalculationResult(rebate, 100m), Times.Once);
    }

    [Fact]
    public void Calculate_WithFailedCalculation_ShouldNotStoreResult()
    {
        // Arrange
        var request = new CalculateRebateRequest
        {
            RebateIdentifier = "rebate123",
            ProductIdentifier = "product456",
            Volume = 10
        };

        var rebate = new Rebate
        {
            Identifier = "rebate123",
            Incentive = IncentiveType.FixedCashAmount,
            Amount = 0m // Invalid amount
        };

        var product = new Product
        {
            Identifier = "product456",
            SupportedIncentives = SupportedIncentiveType.FixedCashAmount
        };

        _mockRebateDataStore.Setup(x => x.GetRebate("rebate123")).Returns(rebate);
        _mockProductDataStore.Setup(x => x.GetProduct("product456")).Returns(product);

        // Act
        var result = _rebateService.Calculate(request);

        // Assert
        result.Success.Should().BeFalse();
        _mockRebateDataStore.Verify(x => x.StoreCalculationResult(It.IsAny<Rebate>(), It.IsAny<decimal>()), Times.Never);
    }

    [Fact]
    public void Calculate_WithUnsupportedIncentiveType_ShouldReturnFailure()
    {
        // Arrange
        var request = new CalculateRebateRequest
        {
            RebateIdentifier = "rebate123",
            ProductIdentifier = "product456",
            Volume = 10
        };

        var rebate = new Rebate
        {
            Identifier = "rebate123",
            Incentive = (IncentiveType)999, // Unsupported type
            Amount = 100m
        };

        var product = new Product
        {
            Identifier = "product456",
            SupportedIncentives = SupportedIncentiveType.FixedCashAmount
        };

        _mockRebateDataStore.Setup(x => x.GetRebate("rebate123")).Returns(rebate);
        _mockProductDataStore.Setup(x => x.GetProduct("product456")).Returns(product);

        // Act
        var result = _rebateService.Calculate(request);

        // Assert
        result.Success.Should().BeFalse();
        _mockRebateDataStore.Verify(x => x.StoreCalculationResult(It.IsAny<Rebate>(), It.IsAny<decimal>()), Times.Never);
    }
}

public class FixedCashAmountStrategyTests
{
    private readonly FixedCashAmountStrategy _strategy;

    public FixedCashAmountStrategyTests()
    {
        _strategy = new FixedCashAmountStrategy();
    }

    [Fact]
    public void CanHandle_WithFixedCashAmount_ShouldReturnTrue()
    {
        // Act
        var result = _strategy.CanHandle(IncentiveType.FixedCashAmount);

        // Assert
        result.Should().BeTrue();
    }

    [Fact]
    public void CanHandle_WithOtherIncentiveTypes_ShouldReturnFalse()
    {
        // Act & Assert
        _strategy.CanHandle(IncentiveType.FixedRateRebate).Should().BeFalse();
        _strategy.CanHandle(IncentiveType.AmountPerUom).Should().BeFalse();
    }

    [Fact]
    public void Calculate_WithValidData_ShouldReturnSuccess()
    {
        // Arrange
        var request = new CalculateRebateRequest { Volume = 10 };
        var rebate = new Rebate { Amount = 100m, Incentive = IncentiveType.FixedCashAmount };
        var product = new Product { SupportedIncentives = SupportedIncentiveType.FixedCashAmount };

        // Act
        var result = _strategy.Calculate(request, rebate, product);

        // Assert
        result.Success.Should().BeTrue();
        result.Amount.Should().Be(100m);
    }

    [Fact]
    public void Calculate_WithNullRebate_ShouldReturnFailure()
    {
        // Arrange
        var request = new CalculateRebateRequest { Volume = 10 };
        var product = new Product { SupportedIncentives = SupportedIncentiveType.FixedCashAmount };

        // Act
        var result = _strategy.Calculate(request, null, product);

        // Assert
        result.Success.Should().BeFalse();
    }

    [Fact]
    public void Calculate_WithUnsupportedProduct_ShouldReturnFailure()
    {
        // Arrange
        var request = new CalculateRebateRequest { Volume = 10 };
        var rebate = new Rebate { Amount = 100m, Incentive = IncentiveType.FixedCashAmount };
        var product = new Product { SupportedIncentives = SupportedIncentiveType.FixedRateRebate };

        // Act
        var result = _strategy.Calculate(request, rebate, product);

        // Assert
        result.Success.Should().BeFalse();
    }

    [Fact]
    public void Calculate_WithZeroAmount_ShouldReturnFailure()
    {
        // Arrange
        var request = new CalculateRebateRequest { Volume = 10 };
        var rebate = new Rebate { Amount = 0m, Incentive = IncentiveType.FixedCashAmount };
        var product = new Product { SupportedIncentives = SupportedIncentiveType.FixedCashAmount };

        // Act
        var result = _strategy.Calculate(request, rebate, product);

        // Assert
        result.Success.Should().BeFalse();
    }
}

public class FixedRateRebateStrategyTests
{
    private readonly FixedRateRebateStrategy _strategy;

    public FixedRateRebateStrategyTests()
    {
        _strategy = new FixedRateRebateStrategy();
    }

    [Fact]
    public void CanHandle_WithFixedRateRebate_ShouldReturnTrue()
    {
        // Act
        var result = _strategy.CanHandle(IncentiveType.FixedRateRebate);

        // Assert
        result.Should().BeTrue();
    }

    [Fact]
    public void Calculate_WithValidData_ShouldReturnSuccess()
    {
        // Arrange
        var request = new CalculateRebateRequest { Volume = 10 };
        var rebate = new Rebate { Percentage = 0.1m, Incentive = IncentiveType.FixedRateRebate };
        var product = new Product { Price = 100m, SupportedIncentives = SupportedIncentiveType.FixedRateRebate };

        // Act
        var result = _strategy.Calculate(request, rebate, product);

        // Assert
        result.Success.Should().BeTrue();
        result.Amount.Should().Be(100m); // 100 * 0.1 * 10
    }

    [Fact]
    public void Calculate_WithNullRebate_ShouldReturnFailure()
    {
        // Arrange
        var request = new CalculateRebateRequest { Volume = 10 };
        var product = new Product { Price = 100m, SupportedIncentives = SupportedIncentiveType.FixedRateRebate };

        // Act
        var result = _strategy.Calculate(request, null, product);

        // Assert
        result.Success.Should().BeFalse();
    }

    [Fact]
    public void Calculate_WithNullProduct_ShouldReturnFailure()
    {
        // Arrange
        var request = new CalculateRebateRequest { Volume = 10 };
        var rebate = new Rebate { Percentage = 0.1m, Incentive = IncentiveType.FixedRateRebate };

        // Act
        var result = _strategy.Calculate(request, rebate, null);

        // Assert
        result.Success.Should().BeFalse();
    }

    [Fact]
    public void Calculate_WithUnsupportedProduct_ShouldReturnFailure()
    {
        // Arrange
        var request = new CalculateRebateRequest { Volume = 10 };
        var rebate = new Rebate { Percentage = 0.1m, Incentive = IncentiveType.FixedRateRebate };
        var product = new Product { Price = 100m, SupportedIncentives = SupportedIncentiveType.FixedCashAmount };

        // Act
        var result = _strategy.Calculate(request, rebate, product);

        // Assert
        result.Success.Should().BeFalse();
    }

    [Theory]
    [InlineData(0, 100, 10)] // Zero percentage
    [InlineData(0.1, 0, 10)] // Zero price
    [InlineData(0.1, 100, 0)] // Zero volume
    public void Calculate_WithInvalidValues_ShouldReturnFailure(decimal percentage, decimal price, decimal volume)
    {
        // Arrange
        var request = new CalculateRebateRequest { Volume = volume };
        var rebate = new Rebate { Percentage = percentage, Incentive = IncentiveType.FixedRateRebate };
        var product = new Product { Price = price, SupportedIncentives = SupportedIncentiveType.FixedRateRebate };

        // Act
        var result = _strategy.Calculate(request, rebate, product);

        // Assert
        result.Success.Should().BeFalse();
    }
}

public class AmountPerUomStrategyTests
{
    private readonly AmountPerUomStrategy _strategy;

    public AmountPerUomStrategyTests()
    {
        _strategy = new AmountPerUomStrategy();
    }

    [Fact]
    public void CanHandle_WithAmountPerUom_ShouldReturnTrue()
    {
        // Act
        var result = _strategy.CanHandle(IncentiveType.AmountPerUom);

        // Assert
        result.Should().BeTrue();
    }

    [Fact]
    public void Calculate_WithValidData_ShouldReturnSuccess()
    {
        // Arrange
        var request = new CalculateRebateRequest { Volume = 5 };
        var rebate = new Rebate { Amount = 20m, Incentive = IncentiveType.AmountPerUom };
        var product = new Product { SupportedIncentives = SupportedIncentiveType.AmountPerUom };

        // Act
        var result = _strategy.Calculate(request, rebate, product);

        // Assert
        result.Success.Should().BeTrue();
        result.Amount.Should().Be(100m); // 20 * 5
    }

    [Fact]
    public void Calculate_WithNullRebate_ShouldReturnFailure()
    {
        // Arrange
        var request = new CalculateRebateRequest { Volume = 5 };
        var product = new Product { SupportedIncentives = SupportedIncentiveType.AmountPerUom };

        // Act
        var result = _strategy.Calculate(request, null, product);

        // Assert
        result.Success.Should().BeFalse();
    }

    [Fact]
    public void Calculate_WithNullProduct_ShouldReturnFailure()
    {
        // Arrange
        var request = new CalculateRebateRequest { Volume = 5 };
        var rebate = new Rebate { Amount = 20m, Incentive = IncentiveType.AmountPerUom };

        // Act
        var result = _strategy.Calculate(request, rebate, null);

        // Assert
        result.Success.Should().BeFalse();
    }

    [Fact]
    public void Calculate_WithUnsupportedProduct_ShouldReturnFailure()
    {
        // Arrange
        var request = new CalculateRebateRequest { Volume = 5 };
        var rebate = new Rebate { Amount = 20m, Incentive = IncentiveType.AmountPerUom };
        var product = new Product { SupportedIncentives = SupportedIncentiveType.FixedCashAmount };

        // Act
        var result = _strategy.Calculate(request, rebate, product);

        // Assert
        result.Success.Should().BeFalse();
    }

    [Theory]
    [InlineData(0, 5)] // Zero amount
    [InlineData(20, 0)] // Zero volume
    public void Calculate_WithInvalidValues_ShouldReturnFailure(decimal amount, decimal volume)
    {
        // Arrange
        var request = new CalculateRebateRequest { Volume = volume };
        var rebate = new Rebate { Amount = amount, Incentive = IncentiveType.AmountPerUom };
        var product = new Product { SupportedIncentives = SupportedIncentiveType.AmountPerUom };

        // Act
        var result = _strategy.Calculate(request, rebate, product);

        // Assert
        result.Success.Should().BeFalse();
    }
}
