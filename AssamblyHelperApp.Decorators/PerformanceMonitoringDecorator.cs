using System.Diagnostics;
using System.Reflection;
using Microsoft.Extensions.Logging;

namespace AssamblyHelperApp.Decorators;

public class PerformanceMonitoringDecorator<T> : DispatchProxy where T : class
{
    private T _target = default!;
    private ILogger _logger = default!;
    private readonly Dictionary<string, List<long>> _performanceMetrics = new();

    protected override object? Invoke(MethodInfo? targetMethod, object?[]? args)
    {
        var methodName = $"{typeof(T).Name}.{targetMethod?.Name}";
        var stopwatch = Stopwatch.StartNew();

        try
        {
            var result = targetMethod?.Invoke(_target, args);
            return result;
        }
        finally
        {
            stopwatch.Stop();
            RecordMetric(methodName, stopwatch.ElapsedMilliseconds);

            if (stopwatch.ElapsedMilliseconds > 200) // Log slow operations
            {
                _logger.LogWarning("Slow operation detected: {MethodName} took {ElapsedMs}ms",
                    methodName, stopwatch.ElapsedMilliseconds);
            }
        }
    }

    private void RecordMetric(string methodName, long elapsedMs)
    {
        if (!_performanceMetrics.ContainsKey(methodName))
        {
            _performanceMetrics[methodName] = new List<long>();
        }

        _performanceMetrics[methodName].Add(elapsedMs);

        // Keep only last 100 measurements
        if (_performanceMetrics[methodName].Count > 100)
        {
            _performanceMetrics[methodName].RemoveAt(0);
        }

        // Log average every 10 calls
        if (_performanceMetrics[methodName].Count % 10 == 0)
        {
            var average = _performanceMetrics[methodName].Average();
            _logger.LogInformation("Performance metric for {MethodName}: Average {AvgMs}ms over last {Count} calls",
                methodName, average, _performanceMetrics[methodName].Count);
        }
    }

    public static T Create(T target, ILogger logger)
    {
        var proxy = Create<T, PerformanceMonitoringDecorator<T>>() as PerformanceMonitoringDecorator<T>;
        proxy!._target = target;
        proxy._logger = logger;
        return (proxy as T)!;
    }
}