using Microsoft.Extensions.DependencyInjection;
using Scrutor;

namespace AssamblyHelperApp.ServiceCollectionExtensions;

// Eski hatalı kod yerine bu kullanın:
public class CustomRegistrationStrategy : RegistrationStrategy
{
    public override void Apply(IServiceCollection services, ServiceDescriptor descriptor)
    {
        // Custom registration logic
        // Eğer service zaten kayıtlıysa skip et
        if (services.Any(s => s.ServiceType == descriptor.ServiceType))
        {
            Console.WriteLine($"Service {descriptor.ServiceType.Name} already registered, skipping...");
            return;
        }

        // Normal registration işlemini yap
        services.Add(descriptor);
        Console.WriteLine($"Registered: {descriptor.ServiceType.Name} -> {descriptor.ImplementationType?.Name}");
    }
}