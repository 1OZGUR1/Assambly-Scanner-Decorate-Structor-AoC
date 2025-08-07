using System.Reflection;
using Microsoft.Extensions.DependencyInjection;

namespace AssamblyHelperApp.ServiceCollectionExtensions;

public static class ServiceDiscovery
{
    public static void PrintRegisteredServices(IServiceCollection services)
    {
        Console.WriteLine("=== Registered Services ===");

        foreach (var service in services.Where(s => s.ServiceType.Namespace?.StartsWith("ScrutorExample") == true))
        {
            var lifetime = service.Lifetime;
            var serviceType = service.ServiceType.Name;
            var implementationType = service.ImplementationType?.Name ??
                                     service.ImplementationFactory?.Method.ReturnType.Name ??
                                     "Factory/Instance";

            Console.WriteLine($"{lifetime,-10} {serviceType,-25} -> {implementationType}");
        }

        Console.WriteLine("===========================");
    }

    public static void PrintDecoratorChain<T>(IServiceProvider serviceProvider)
    {
        Console.WriteLine($"=== Decorator Chain for {typeof(T).Name} ===");

        var service = serviceProvider.GetService<T>();
        var currentType = service?.GetType();
        int level = 0;

        while (currentType != null)
        {
            var indent = new string(' ', level * 2);
            Console.WriteLine($"{indent}Level {level}: {currentType.Name}");

            // Try to find inner service through reflection
            var innerField = currentType.GetFields(BindingFlags.NonPublic | BindingFlags.Instance)
                .FirstOrDefault(f => f.Name.Contains("inner") || f.Name.Contains("_target"));

            if (innerField != null)
            {
                var innerService = innerField.GetValue(service);
                currentType = innerService?.GetType();
                level++;
            }
            else
            {
                break;
            }
        }

        Console.WriteLine("=============================");
    }
}