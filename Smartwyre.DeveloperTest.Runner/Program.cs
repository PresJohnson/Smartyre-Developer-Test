using System;
using Microsoft.Extensions.DependencyInjection;
using Smartwyre.DeveloperTest.Data;
using Smartwyre.DeveloperTest.Services;
using Smartwyre.DeveloperTest.Services.Strategies;
using Smartwyre.DeveloperTest.Types;

namespace Smartwyre.DeveloperTest.Runner;

class Program
{
    static void Main(string[] args)
    {
        // Set up dependency injection
        var services = new ServiceCollection();
        ConfigureServices(services);
        var serviceProvider = services.BuildServiceProvider();

        // Get the rebate service
        var rebateService = serviceProvider.GetRequiredService<IRebateService>();

        Console.WriteLine("=== Smartwyre Rebate Calculator ===");
        Console.WriteLine();

        // Handle command line arguments if provided
        if (args.Length >= 3)
        {
            try
            {
                var request = new CalculateRebateRequest
                {
                    RebateIdentifier = args[0],
                    ProductIdentifier = args[1],
                    Volume = decimal.Parse(args[2])
                };

                var result = rebateService.Calculate(request);
                DisplayResult(result);
                return;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error processing command line arguments: {ex.Message}");
                Console.WriteLine();
            }
        }

        // Interactive mode
        RunInteractiveMode(rebateService);
    }

    private static void ConfigureServices(IServiceCollection services)
    {
        // Register data stores
        services.AddSingleton<IRebateDataStore, RebateDataStore>();
        services.AddSingleton<IProductDataStore, ProductDataStore>();

        // Register strategies
        services.AddSingleton<IIncentiveCalculationStrategy, FixedCashAmountStrategy>();
        services.AddSingleton<IIncentiveCalculationStrategy, FixedRateRebateStrategy>();
        services.AddSingleton<IIncentiveCalculationStrategy, AmountPerUomStrategy>();

        // Register main service
        services.AddSingleton<IRebateService, RebateService>();
    }

    private static void RunInteractiveMode(IRebateService rebateService)
    {
        Console.WriteLine("Interactive Mode - Enter rebate calculation details:");
        Console.WriteLine();

        while (true)
        {
            try
            {
                var request = GetUserInput();
                if (request == null) break;

                var result = rebateService.Calculate(request);
                DisplayResult(result);

                Console.WriteLine();
                Console.Write("Calculate another rebate? (y/n): ");
                var continueChoice = Console.ReadLine()?.ToLower();
                if (continueChoice != "y" && continueChoice != "yes")
                {
                    break;
                }
                Console.WriteLine();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
                Console.WriteLine();
            }
        }

        Console.WriteLine("Thank you for using Smartwyre Rebate Calculator!");
    }

    private static CalculateRebateRequest? GetUserInput()
    {
        Console.Write("Enter rebate identifier (or 'quit' to exit): ");
        var rebateId = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(rebateId) || rebateId.ToLower() == "quit")
        {
            return null;
        }

        Console.Write("Enter product identifier: ");
        var productId = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(productId))
        {
            throw new ArgumentException("Product identifier cannot be empty");
        }

        Console.Write("Enter volume: ");
        var volumeInput = Console.ReadLine();
        if (!decimal.TryParse(volumeInput, out var volume) || volume <= 0)
        {
            throw new ArgumentException("Volume must be a positive number");
        }

        return new CalculateRebateRequest
        {
            RebateIdentifier = rebateId,
            ProductIdentifier = productId,
            Volume = volume
        };
    }

    private static void DisplayResult(CalculateRebateResult result)
    {
        Console.WriteLine();
        Console.WriteLine("=== Calculation Result ===");
        
        if (result.Success)
        {
            Console.WriteLine($"✅ Success! Rebate amount: ${result.Amount:F2}");
        }
        else
        {
            Console.WriteLine("❌ Calculation failed. Please check your input and try again.");
        }
        
        Console.WriteLine();
    }
}
