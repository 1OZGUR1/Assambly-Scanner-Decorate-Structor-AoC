using System.Diagnostics;
using System.Reflection;
using System.Text.Json;
using Microsoft.Extensions.Logging;

namespace AssamblyHelperApp.Decorators;

public class LoggingDecorator<T> : DispatchProxy where T : class
{
    private T _target = default!;
    private ILogger _logger = default!;

    protected override object? Invoke(MethodInfo? targetMethod, object?[]? args)
    {
        var stopwatch = Stopwatch.StartNew();
        var methodName = $"{typeof(T).Name}.{targetMethod?.Name}";

        _logger.LogInformation("Executing {MethodName} with args: {Args}",
            methodName, args != null ? JsonSerializer.Serialize(args) : "null");

        try
        {
            var result = targetMethod?.Invoke(_target, args);

            stopwatch.Stop();
            _logger.LogInformation("Completed {MethodName} in {ElapsedMs}ms",
                methodName, stopwatch.ElapsedMilliseconds);

            return result;
        }
        catch (Exception ex)
        {
            stopwatch.Stop();
            _logger.LogError(ex, "Error in {MethodName} after {ElapsedMs}ms",
                methodName, stopwatch.ElapsedMilliseconds);
            throw;
        }
    }

    public static T Create(T target, ILogger logger)
    {
        var proxy = Create<T, LoggingDecorator<T>>() as LoggingDecorator<T>;
        proxy!._target = target;
        proxy._logger = logger;
        return (proxy as T)!;
    }
}