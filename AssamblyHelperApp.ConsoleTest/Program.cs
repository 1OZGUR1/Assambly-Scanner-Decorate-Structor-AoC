// See https://aka.ms/new-console-template for more information

using AssamblyHelperApp.Core;
using AssamblyHelperApp.ServiceCollectionExtensions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System.Reflection;

class Program
{
    static async Task Main(string[] args)
    {
        Console.WriteLine("🚀 Scrutor Assembly Scanning and Decoration Demo");
        Console.WriteLine("================================================");

        // Setup DI Container with Scrutor
        var services = new ServiceCollection();
        services.AddScrutorServices();

        // Build service provider
        var serviceProvider = services.BuildServiceProvider();

        // Print registered services for debugging
        ServiceDiscovery.PrintRegisteredServices(services);

        // Print decorator chains
        ServiceDiscovery.PrintDecoratorChain<IOrderService>(serviceProvider);
        ServiceDiscovery.PrintDecoratorChain<IEmailService>(serviceProvider);

        Console.WriteLine("\n🧪 Running Test Scenarios...\n");

        // Run test scenarios
        await RunTestScenarios(serviceProvider);

        Console.WriteLine("\n✅ Demo completed! Press any key to exit...");
        Console.ReadKey();
    }

    static async Task RunTestScenarios(IServiceProvider serviceProvider)
    {
        var orderService = serviceProvider.GetRequiredService<IOrderService>();
        var userService = serviceProvider.GetRequiredService<IUserService>();
        var logger = serviceProvider.GetRequiredService<ILogger<Program>>();

        try
        {
            // Scenario 1: Create User
            logger.LogInformation("=== Scenario 1: Creating User ===");
            var createUserRequest = new CreateUserRequest
            {
                Name = "John Doe",
                Email = "john.doe@example.com"
            };

            var user = await userService.CreateUserAsync(createUserRequest);
            Console.WriteLine($"✅ User created: {user.Id} - {user.Name}");

            // Scenario 2: Create Order (demonstrates full decorator chain)
            logger.LogInformation("\n=== Scenario 2: Creating Order ===");
            var createOrderRequest = new CreateOrderRequest
            {
                UserId = user.Id,
                Items = new List<OrderItem>
                    {
                        new() { ProductId = 1, ProductName = "Laptop", Quantity = 1, Price = 999.99m },
                        new() { ProductId = 2, ProductName = "Mouse", Quantity = 2, Price = 25.50m }
                    }
            };

            var order = await orderService.CreateOrderAsync(createOrderRequest);
            Console.WriteLine($"✅ Order created: {order.Id} - Status: {order.Status}");

            // Scenario 3: Get Order (demonstrates caching)
            logger.LogInformation("\n=== Scenario 3: Getting Order (Cache Demo) ===");

            // First call - cache miss
            var retrievedOrder1 = await orderService.GetOrderByIdAsync(order.Id);
            Console.WriteLine($"📥 First retrieval: {retrievedOrder1.Id} - {retrievedOrder1.Status}");

            // Second call - cache hit
            var retrievedOrder2 = await orderService.GetOrderByIdAsync(order.Id);
            Console.WriteLine($"📦 Second retrieval (cached): {retrievedOrder2.Id} - {retrievedOrder2.Status}");

            // Scenario 4: Create High-Value Order (demonstrates payment failure)
            logger.LogInformation("\n=== Scenario 4: High-Value Order (Payment Failure) ===");
            var highValueOrderRequest = new CreateOrderRequest
            {
                UserId = user.Id,
                Items = new List<OrderItem>
                    {
                        new() { ProductId = 3, ProductName = "Server", Quantity = 2, Price = 2500.00m }
                    }
            };

            var highValueOrder = await orderService.CreateOrderAsync(highValueOrderRequest);
            Console.WriteLine($"❌ High-value order: {highValueOrder.Id} - Status: {highValueOrder.Status}");

            // Scenario 5: Cancel Order (demonstrates cache invalidation)
            logger.LogInformation("\n=== Scenario 5: Cancel Order (Cache Invalidation) ===");
            var cancelResult = await orderService.CancelOrderAsync(order.Id);
            Console.WriteLine($"🚫 Order cancellation result: {cancelResult}");

            // Verify cache invalidation
            var cancelledOrder = await orderService.GetOrderByIdAsync(order.Id);
            Console.WriteLine($"📋 Order after cancellation: {cancelledOrder.Status}");

            // Scenario 6: Performance Testing (demonstrates performance monitoring)
            logger.LogInformation("\n=== Scenario 6: Performance Testing ===");
            var tasks = new List<Task>();

            for (int i = 0; i < 15; i++)
            {
                var taskId = i;
                tasks.Add(Task.Run(async () =>
                {
                    var testOrder = await orderService.GetOrderByIdAsync(order.Id);
                    Console.WriteLine($"🔄 Concurrent request {taskId} completed");
                }));
            }

            await Task.WhenAll(tasks);
            Console.WriteLine("✅ Performance testing completed");

            // Scenario 7: Error Handling (demonstrates retry decorator)
            logger.LogInformation("\n=== Scenario 7: Error Handling Demo ===");
            try
            {
                var emailService = serviceProvider.GetRequiredService<IEmailService>();
                await emailService.SendEmailAsync("invalid@domain", "Test", "Test message");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Expected error handled: {ex.Message}");
            }

            // Scenario 8: Service Resolution Verification
            logger.LogInformation("\n=== Scenario 8: Service Resolution Verification ===");
            VerifyServiceResolution(serviceProvider);

        }
        catch (Exception ex)
        {
            logger.LogError(ex, "❌ Error during test scenarios");
            Console.WriteLine($"Error: {ex.Message}");
        }
    }

    static void VerifyServiceResolution(IServiceProvider serviceProvider)
    {
        var serviceTypes = new[]
        {
                typeof(IOrderService),
                typeof(IEmailService),
                typeof(IPaymentService),
                typeof(IUserService),
                typeof(INotificationService)
            };

        foreach (var serviceType in serviceTypes)
        {
            try
            {
                var service = serviceProvider.GetRequiredService(serviceType);
                var actualType = service.GetType();

                Console.WriteLine($"✅ {serviceType.Name} -> {actualType.Name}");

                // Check if it's decorated
                var isDecorated = !actualType.Name.Contains("Service") ||
                                 actualType.Name.Contains("Decorator") ||
                                 actualType.BaseType == typeof(DispatchProxy);

                if (isDecorated)
                {
                    Console.WriteLine($"   🎭 Service is decorated");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Failed to resolve {serviceType.Name}: {ex.Message}");
            }
        }
    }
}

// Extension methods for enhanced debugging
public static class DebuggingExtensions
{
    public static void LogServiceResolution<T>(this IServiceProvider serviceProvider, ILogger logger)
    {
        try
        {
            var service = serviceProvider.GetRequiredService<T>();
            var serviceType = typeof(T);
            var actualType = service!.GetType();

            logger.LogInformation("Service Resolution: {ServiceType} -> {ActualType}",
                serviceType.Name, actualType.Name);

            // Log decorator chain
            var decoratorChain = GetDecoratorChain(service);
            if (decoratorChain.Count > 1)
            {
                logger.LogInformation("Decorator Chain: {Chain}",
                    string.Join(" -> ", decoratorChain.Select(t => t.Name)));
            }
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to resolve service {ServiceType}", typeof(T).Name);
        }
    }

    private static List<Type> GetDecoratorChain(object service)
    {
        var chain = new List<Type>();
        var current = service;

        while (current != null)
        {
            chain.Add(current.GetType());

            // Try to find inner service
            var innerField = current.GetType()
                .GetFields(BindingFlags.NonPublic | BindingFlags.Instance)
                .FirstOrDefault(f => f.Name.Contains("inner") ||
                               f.Name.Contains("_target") ||
                               f.Name.Contains("_decorated"));

            if (innerField != null)
            {
                current = innerField.GetValue(current);
            }
            else
            {
                break;
            }
        }

        return chain;
    }
}

// Performance metrics collector
public class PerformanceMetrics
{
    private static readonly Dictionary<string, List<TimeSpan>> _metrics = new();
    private static readonly object _lock = new();

    public static void RecordMetric(string operationName, TimeSpan duration)
    {
        lock (_lock)
        {
            if (!_metrics.ContainsKey(operationName))
            {
                _metrics[operationName] = new List<TimeSpan>();
            }

            _metrics[operationName].Add(duration);

            // Keep only last 1000 measurements
            if (_metrics[operationName].Count > 1000)
            {
                _metrics[operationName].RemoveRange(0, 100);
            }
        }
    }

    public static void PrintMetrics()
    {
        lock (_lock)
        {
            Console.WriteLine("\n📊 Performance Metrics Summary:");
            Console.WriteLine("================================");

            foreach (var kvp in _metrics)
            {
                var durations = kvp.Value;
                if (durations.Any())
                {
                    var avg = durations.Average(d => d.TotalMilliseconds);
                    var min = durations.Min(d => d.TotalMilliseconds);
                    var max = durations.Max(d => d.TotalMilliseconds);

                    Console.WriteLine($"{kvp.Key}:");
                    Console.WriteLine($"  Calls: {durations.Count}");
                    Console.WriteLine($"  Avg: {avg:F2}ms");
                    Console.WriteLine($"  Min: {min:F2}ms");
                    Console.WriteLine($"  Max: {max:F2}ms");
                    Console.WriteLine();
                }
            }
        }
    }
}