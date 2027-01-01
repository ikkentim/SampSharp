using System.Diagnostics;
using System.Reflection;
using Microsoft.Extensions.Logging;
using SampSharp.OpenMp.Core;

namespace SampSharp.Entities;

internal sealed partial class TimerSystem : ITickingSystem, ITimerService
{
    private static readonly TimeSpan _lowIntervalThreshold = TimeSpan.FromSeconds(1.0 / 50); // 50Hz
    private readonly ILogger<TimerSystem> _logger;

    private readonly IServiceProvider _serviceProvider;
    private readonly ISystemRegistry _systemRegistry;

    private readonly List<TimerInfo> _timers = [];

    // The timers of methods with a TimerAttribute, so that a hot reload can update them
    private readonly Dictionary<(Type, MethodInfo), TimerInfo> _attributeTimers = [];
    private long _lastTick;

    // The index of the timer which Tick is invoking, which Stop adjusts when it removes a timer
    private int _tickIndex;

    public TimerSystem(IServiceProvider serviceProvider, ILogger<TimerSystem> logger, ISystemRegistry systemRegistry)
    {
        _serviceProvider = serviceProvider;
        _logger = logger;
        _systemRegistry = systemRegistry;
        
        _lastTick = Stopwatch.GetTimestamp();
        
        systemRegistry.Register(() =>
        {
            CreateTimersFromAssemblies();
            HotReload.Register(() =>
            {
                _lastTick = Stopwatch.GetTimestamp();
                CreateTimersFromAssemblies();
            });
        });
    }

    public void Tick()
    {
        if (_timers.Count == 0)
        {
            return;
        }

        var timestamp = Stopwatch.GetTimestamp();

        // Don't user foreach for performance reasons
        // ReSharper disable once ForCanBeConvertedToForeach
        for (_tickIndex = 0; _tickIndex < _timers.Count; _tickIndex++)
        {
            var timer = _timers[_tickIndex];

            // IMPORTANT:
            // Both NextTick and timestamp are in Stopwatch ticks, so the comparison is valid across platforms.
            // A stopped timer must not catch up on the intervals which it missed
            while (timer.IsActive && timer.NextTick <= timestamp)
            {
                try
                {
                    timer.Invoke();
                }
                catch (Exception ex)
                {
                    var context = "timer";

                    if (timer.Reference?.Method != null)
                    {
                        context = $"timer {timer.Reference.Method.DeclaringType}.{timer.Reference.Method.Name}";
                    }

                    SampSharpExceptionHandler.HandleException(context, ex);
                }

                timer.NextTick += timer.IntervalTicks;
            }
        }

        _lastTick = timestamp;
    }

    public TimerReference Delay(Action<IServiceProvider> action, TimeSpan delay)
    {
        return Start((sp, reference) =>
        {
            Stop(reference);
            action(sp);
        }, delay);
    }

    public void Stop(TimerReference timer)
    {
        ArgumentNullException.ThrowIfNull(timer);
        timer.Info.IsActive = false;

        var index = _timers.IndexOf(timer.Info);
        if (index < 0)
        {
            return;
        }

        _timers.RemoveAt(index);

        // The timers after the removed one move down, and Tick must not skip one of them
        if (index <= _tickIndex)
        {
            _tickIndex--;
        }
    }

    public TimerReference Start(Action<IServiceProvider> action, TimeSpan interval)
    {
        return Start((sp, _) => action(sp), interval);
    }

    public TimerReference Start(Action<IServiceProvider, TimerReference> action, TimeSpan interval)
    {
        ArgumentNullException.ThrowIfNull(action);

        if (!IsValidInterval(interval))
        {
            throw new ArgumentOutOfRangeException(nameof(interval), interval, "The interval should be a nonzero positive value.");
        }

        long intervalStopwatchTicks = StopwatchTime.ToStopwatchTicks(interval);
        var invoker = new TimerInfo(
            intervalTicks: intervalStopwatchTicks, 
            // IMPORTANT: 
            // Keeping everything in Stopwatch ticks ensures correct behavior cross-plataform.
            nextTick: Stopwatch.GetTimestamp() + intervalStopwatchTicks, 
            invoke: null!, 
            isActive: true
        );

        var reference = new TimerReference(invoker, action.Target, action.Method);

        invoker.Invoke = () => action(_serviceProvider, reference);
        invoker.Reference = reference;

        _timers.Add(invoker);

        return reference;
    }

    internal static bool IsValidInterval(TimeSpan interval)
    {
        return interval >= TimeSpan.FromTicks(1);
    }

    private void CreateTimersFromAssemblies()
    {
        var tick = _lastTick;
        // Find methods with TimerAttribute in any loaded system.
        var events = ClassScanner.Create()
            .IncludeTypes(_systemRegistry.GetSystemTypes().Span)
            .IncludeNonPublicMembers()
            .Implements<ISystem>()
            .ScanMethods<TimerAttribute>();

        // After a hot reload, the timers of methods which no longer have the attribute are removed
        var removed = _attributeTimers.Keys.ToHashSet();

        // Create timer invokers and store timer info in registry.
        foreach (var (target, method, attribute) in events)
        {
            if (_logger.IsEnabled(LogLevel.Debug))
            {
                LogTimerAdded(target, method.Name);
            }
         
            if (!IsValidInterval(attribute.IntervalTimeSpan))
            {
                LogInvalidInterval(method, attribute.IntervalTimeSpan);
                continue;
            }

            // The timer exists after a hot reload, of which the interval may have changed
            if (_attributeTimers.TryGetValue((target, method), out var existing))
            {
                removed.Remove((target, method));

                var interval = StopwatchTime.ToStopwatchTicks(attribute.IntervalTimeSpan);
                if (existing.IntervalTicks != interval)
                {
                    existing.IntervalTicks = interval;
                    existing.NextTick = tick + interval;
                }

                continue;
            }

            var service = _serviceProvider.GetService(target);

            if (service == null)
            {
                LogMissingService();
                continue;
            }

            var parameterInfos = method.GetParameters()
                .Select(info => new MethodParameterSource(info) { IsService = true })
                .ToArray();

            var compiled = MethodInvokerFactory.Compile(method, parameterInfos);

            if (attribute.IntervalTimeSpan < _lowIntervalThreshold)
            {
                LogLowInterval(target, method.Name, attribute.IntervalTimeSpan);
            }

            long intervalStopwatchTicks = StopwatchTime.ToStopwatchTicks(attribute.IntervalTimeSpan);
            var timer = new TimerInfo(
                intervalTicks: intervalStopwatchTicks,
                // IMPORTANT: 
                // Keeping everything in Stopwatch ticks ensures correct behavior cross-plataform.
                nextTick: tick + intervalStopwatchTicks, 
                invoke: () => compiled(service, null, _serviceProvider, null), 
                isActive: true
            );

            timer.Reference = new TimerReference(timer, service, method);

            _timers.Add(timer);
            _attributeTimers[(target, method)] = timer;
        }

        foreach (var key in removed)
        {
            Stop(_attributeTimers[key].Reference!);
            _attributeTimers.Remove(key);
        }
    }

    [LoggerMessage(LogLevel.Debug, "Adding timer on {Type}.{Method}.")]
    private partial void LogTimerAdded(Type type, string method);

    [LoggerMessage(LogLevel.Error, "Timer {Method} could not be registered the interval {Interval} is invalid.")]
    private partial void LogInvalidInterval(MethodInfo method, TimeSpan interval);

    [LoggerMessage(LogLevel.Warning, "Timer {Type}.{Method} has a low interval of {Interval}.")]
    private partial void LogLowInterval(Type type, string method, TimeSpan interval);

    [LoggerMessage(LogLevel.Debug, "Skipping timer registration because the service could not be loaded.")]
    private partial void LogMissingService();
}