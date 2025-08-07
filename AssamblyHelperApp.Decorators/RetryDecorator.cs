using System.Reflection;
using Microsoft.Extensions.Logging;

namespace AssamblyHelperApp.Decorators;

public class RetryDecorator<T> : DispatchProxy where T : class
{
    private T _target = default!;
    private ILogger _logger = default!;
    private readonly int _maxRetries = 3;
    private readonly TimeSpan _retryDelay = TimeSpan.FromMilliseconds(100);

    protected override object? Invoke(MethodInfo? targetMethod, object?[]? args)
    {
        var methodName = $"{typeof(T).Name}.{targetMethod?.Name}";

        for (int attempt = 1; attempt <= _maxRetries; attempt++)
        {
            try
            {
                var result = targetMethod?.Invoke(_target, args);

                if (attempt > 1)
                {
                    _logger.LogInformation("Success on attempt {Attempt} for {MethodName}",
                        attempt, methodName);
                }

                return result;
            }
            catch (Exception ex) when (attempt < _maxRetries && IsRetriableException(ex))
            {
                _logger.LogWarning("Attempt {Attempt} failed for {MethodName}: {Error}. Retrying in {DelayMs}ms",
                    attempt, methodName, ex.Message, _retryDelay.TotalMilliseconds);

                Thread.Sleep(_retryDelay);
            }
        }

        // Final attempt without catching exceptions
        return targetMethod?.Invoke(_target, args);
    }

    private static bool IsRetriableException(Exception ex)
    {
        // Define which exceptions are retriable
        return ex is HttpRequestException ||
               ex is TimeoutException ||
               ex is TaskCanceledException ||
               (ex.InnerException != null && IsRetriableException(ex.InnerException));
    }

    public static T Create(T target, ILogger logger)
    {
        var proxy = Create<T, RetryDecorator<T>>() as RetryDecorator<T>;
        proxy!._target = target;
        proxy._logger = logger;
        return (proxy as T)!;
    }
}