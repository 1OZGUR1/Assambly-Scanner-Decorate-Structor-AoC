using AssamblyHelperApp.Core;
using AssamblyHelperApp.Decorators;
using AssamblyHelperApp.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Caching.Memory;
using Scrutor;

namespace AssamblyHelperApp.ServiceCollectionExtensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddScrutorServices(this IServiceCollection services)
    {
        // 1. ÖNCE basic service'leri ekle
        services.AddMemoryCache();
        services.AddLogging(builder => builder.AddConsole().SetMinimumLevel(LogLevel.Information));

        // 2. Manuel service registration (kesin çalışır)
        services.AddScoped<IEmailService, EmailService>();
        services.AddScoped<IOrderService, OrderService>();
        services.AddScoped<IPaymentService, PaymentService>();
        services.AddScoped<IUserService, UserService>();
        services.AddTransient<INotificationService, NotificationService>();

        // Debug: Registration kontrolü
        Console.WriteLine("✅ Services registered manually");

        // 3. SONRA decorator'ları uygula
        ApplyDecorators(services);

        return services;
    }

    // Assembly scanning kullanmak isterseniz bu versiyonu deneyin
    public static IServiceCollection AddScrutorServicesWithScanning(this IServiceCollection services)
    {
        services.AddMemoryCache();
        services.AddLogging(builder => builder.AddConsole().SetMinimumLevel(LogLevel.Information));

        // Önce implementation'ların bulunduğu assembly'yi tara
        services.Scan(scan => scan
            .FromAssemblyOf<EmailService>() // Implementation class'ını kullan, interface'i değil
            .AddClasses(classes => classes.AssignableTo<IScopedService>())
            .AsImplementedInterfaces()
            .WithScopedLifetime()

            .AddClasses(classes => classes.AssignableTo<ITransientService>())
            .AsImplementedInterfaces()
            .WithTransientLifetime()

            .AddClasses(classes => classes.AssignableTo<ISingletonService>())
            .AsImplementedInterfaces()
            .WithSingletonLifetime()
        );

        // Debug çıktısı
        var registeredServices = services.Where(s => s.ServiceType.Namespace?.Contains("AssamblyHelperApp") == true);
        Console.WriteLine("=== REGISTERED SERVICES ===");
        foreach (var service in registeredServices)
        {
            Console.WriteLine($"{service.ServiceType.Name} -> {service.ImplementationType?.Name ?? "Factory"}");
        }

        ApplyDecorators(services);
        return services;
    }

    private static void ApplyDecorators(IServiceCollection services)
    {
        try
        {
            // Önce concrete decorator'lar
            services.Decorate<IOrderService, CachingOrderServiceDecorator>();
            Console.WriteLine("✅ CachingOrderServiceDecorator applied");

            // Sonra DispatchProxy decorator'lar
            services.Decorate<IOrderService>((inner, serviceProvider) =>
            {
                var logger = serviceProvider.GetRequiredService<ILogger<PerformanceMonitoringDecorator<IOrderService>>>();
                return PerformanceMonitoringDecorator<IOrderService>.Create(inner, logger);
            });

            services.Decorate<IEmailService>((inner, serviceProvider) =>
            {
                var logger = serviceProvider.GetRequiredService<ILogger<PerformanceMonitoringDecorator<IEmailService>>>();
                return PerformanceMonitoringDecorator<IEmailService>.Create(inner, logger);
            });

            services.Decorate<IPaymentService>((inner, serviceProvider) =>
            {
                var logger = serviceProvider.GetRequiredService<ILogger<PerformanceMonitoringDecorator<IPaymentService>>>();
                return PerformanceMonitoringDecorator<IPaymentService>.Create(inner, logger);
            });

            Console.WriteLine("✅ Performance monitoring decorators applied");

            // Retry decorator'lar
            services.Decorate<IEmailService>((inner, serviceProvider) =>
            {
                var logger = serviceProvider.GetRequiredService<ILogger<RetryDecorator<IEmailService>>>();
                return RetryDecorator<IEmailService>.Create(inner, logger);
            });

            services.Decorate<IPaymentService>((inner, serviceProvider) =>
            {
                var logger = serviceProvider.GetRequiredService<ILogger<RetryDecorator<IPaymentService>>>();
                return RetryDecorator<IPaymentService>.Create(inner, logger);
            });

            Console.WriteLine("✅ Retry decorators applied");

            // En son logging decorator'lar
            services.Decorate<IOrderService>((inner, serviceProvider) =>
            {
                var logger = serviceProvider.GetRequiredService<ILogger<LoggingDecorator<IOrderService>>>();
                return LoggingDecorator<IOrderService>.Create(inner, logger);
            });

            services.Decorate<IEmailService>((inner, serviceProvider) =>
            {
                var logger = serviceProvider.GetRequiredService<ILogger<LoggingDecorator<IEmailService>>>();
                return LoggingDecorator<IEmailService>.Create(inner, logger);
            });

            services.Decorate<IPaymentService>((inner, serviceProvider) =>
            {
                var logger = serviceProvider.GetRequiredService<ILogger<LoggingDecorator<IPaymentService>>>();
                return LoggingDecorator<IPaymentService>.Create(inner, logger);
            });

            services.Decorate<IUserService>((inner, serviceProvider) =>
            {
                var logger = serviceProvider.GetRequiredService<ILogger<LoggingDecorator<IUserService>>>();
                return LoggingDecorator<IUserService>.Create(inner, logger);
            });

            Console.WriteLine("✅ Logging decorators applied");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ Decorator application failed: {ex.Message}");
            throw;
        }
    }

    // Güvenli decorator uygulama - service yoksa skip eder
    private static void ApplyDecoratorsWithCheck(IServiceCollection services)
    {
        var registeredServiceTypes = services.Select(s => s.ServiceType).ToHashSet();

        if (registeredServiceTypes.Contains(typeof(IOrderService)))
        {
            services.Decorate<IOrderService, CachingOrderServiceDecorator>();
            services.Decorate<IOrderService>((inner, serviceProvider) =>
            {
                var logger = serviceProvider.GetRequiredService<ILogger<LoggingDecorator<IOrderService>>>();
                return LoggingDecorator<IOrderService>.Create(inner, logger);
            });
        }

        if (registeredServiceTypes.Contains(typeof(IEmailService)))
        {
            services.Decorate<IEmailService>((inner, serviceProvider) =>
            {
                var logger = serviceProvider.GetRequiredService<ILogger<LoggingDecorator<IEmailService>>>();
                return LoggingDecorator<IEmailService>.Create(inner, logger);
            });
        }

        if (registeredServiceTypes.Contains(typeof(IPaymentService)))
        {
            services.Decorate<IPaymentService>((inner, serviceProvider) =>
            {
                var logger = serviceProvider.GetRequiredService<ILogger<LoggingDecorator<IPaymentService>>>();
                return LoggingDecorator<IPaymentService>.Create(inner, logger);
            });
        }

        if (registeredServiceTypes.Contains(typeof(IUserService)))
        {
            services.Decorate<IUserService>((inner, serviceProvider) =>
            {
                var logger = serviceProvider.GetRequiredService<ILogger<LoggingDecorator<IUserService>>>();
                return LoggingDecorator<IUserService>.Create(inner, logger);
            });
        }
    }

    // Debugging helper
    public static void PrintRegisteredServices(IServiceCollection services)
    {
        Console.WriteLine("\n=== ALL REGISTERED SERVICES ===");
        foreach (var service in services.Where(s => s.ServiceType.Namespace?.Contains("AssamblyHelperApp") == true))
        {
            var lifetime = service.Lifetime;
            var serviceType = service.ServiceType.Name;
            var implementationType = service.ImplementationType?.Name ??
                                   service.ImplementationFactory?.Method.ReturnType.Name ??
                                   "Instance/Factory";

            Console.WriteLine($"{lifetime,-10} {serviceType,-25} -> {implementationType}");
        }
        Console.WriteLine("==============================\n");
    }
}