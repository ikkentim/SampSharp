using System.Collections.Concurrent;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using System.Runtime.CompilerServices;
using Microsoft.Extensions.Logging;
using SampSharp.OpenMp.Core;

namespace SampSharp.Entities;

#pragma warning disable CS0618 // Type or member is obsolete
internal sealed partial class EventDispatcher : IEventDispatcher, IEventService
#pragma warning restore CS0618 // Type or member is obsolete
{
    private const string ComponentAddedEvent = "OnComponentAdded";
    private const string ComponentDestroyingEvent = "OnComponentDestroying";

    private static readonly Type[] _defaultParameterTypes =
    [
        typeof(string)
    ];

    // Boxing a bool default on every invocation would allocate.
    private static readonly object _boxedTrue = true;
    private static readonly object _boxedFalse = false;

    private readonly IEntityManager _entityManager;

    private readonly Dictionary<string, Event> _events = new();
    private readonly ILogger<EventDispatcher> _logger;
    private readonly IUnhandledExceptionHandler _unhandledExceptionHandler;
    private readonly IServiceProvider _serviceProvider;

    /// <summary>
    /// Initializes a new instance of the <see cref="EventDispatcher" /> class.
    /// </summary>
    public EventDispatcher(IServiceProvider serviceProvider, IEntityManager entityManager, ILogger<EventDispatcher> logger, ISystemRegistry systemRegistry,
        IUnhandledExceptionHandler unhandledExceptionHandler)
    {
        _serviceProvider = serviceProvider;
        _entityManager = entityManager;
        _logger = logger;
        _unhandledExceptionHandler = unhandledExceptionHandler;

        if (entityManager is EntityManager manager)
        {
            manager.ComponentAdded += component => InvokeComponentEvent(ComponentAddedEvent, component);
            manager.ComponentDestroying += component => InvokeComponentEvent(ComponentDestroyingEvent, component);
        }

        systemRegistry.Register(() =>
        {
            LoadTargetSites(systemRegistry);
            HotReload.Register(() => ReloadTargetSites(systemRegistry));
        });
    }

    public void UseMiddleware(string name, Func<EventDelegate, EventDelegate> middleware)
    {
        ArgumentNullException.ThrowIfNull(name);
        ArgumentNullException.ThrowIfNull(middleware);

        var @event = GetOrCreateEvent(name);
        @event.ClearCache();
        @event.Middleware.Add(middleware);
    }

    public void Invoke(string name, params ReadOnlySpan<object> arguments)
    {
        ArgumentNullException.ThrowIfNull(name);

        if (!_events.TryGetValue(name, out var @event))
        {
            return;
        }

        if (!@event.Cache.TryGetValue(NullValue.Instance, out var invoke))
        {
            invoke = CreateEventInvoke(@event, null);
            @event.Cache.TryAdd(NullValue.Instance, invoke);
        }

        invoke(arguments);
    }

    /// <summary>
    /// Returns whether an event with the specified <paramref name="name" /> has handlers or middleware. Invoking an event
    /// which has neither only returns the default value.
    /// </summary>
    public bool IsHandled(string name)
    {
        return _events.TryGetValue(name, out var @event) && (@event.TargetSites.Count > 0 || @event.Middleware.Count > 0);
    }

    [return: NotNullIfNotNull(nameof(defaultValue))]
    public T InvokeAs<T>(string name, T defaultValue, params ReadOnlySpan<object> arguments)
    {
        ArgumentNullException.ThrowIfNull(name);

        if (!_events.TryGetValue(name, out var @event))
        {
            return defaultValue;
        }

        var defaultResult = typeof(T) == typeof(bool)
            ? Unsafe.As<T, bool>(ref defaultValue) ? _boxedTrue : _boxedFalse
            : (object?)defaultValue;
        var defaultKey = defaultResult ?? NullValue.Instance;
        if (!@event.Cache.TryGetValue(defaultKey, out var invoke))
        {
            invoke = CreateEventInvoke(@event, defaultResult);
            @event.Cache.TryAdd(defaultKey, invoke);
        }

        var result = invoke(arguments);

        if (typeof(T) == typeof(bool) && result is MethodResult m)
        {
            var value = m.Value;
            return Unsafe.As<bool, T>(ref value);
        }

        if (result is T resultAsT)
        {
            return resultAsT;
        }

        if (result is Task<T> { IsCompleted: true } taskT)
        {
            return taskT.Result;
        }

        return defaultValue;
    }

    private void InvokeComponentEvent(string name, Component component)
    {
        // Passing the entity boxes it, which is only needed if the event is handled.
        if (_events.ContainsKey(name))
        {
            Invoke(name, component, component.Entity);
        }
    }

    private void HandleTask(Task task)
    {
        if (task.IsCompleted)
        {
            HandleTaskException(task);
        }
        else
        {
            task.ContinueWith(HandleTaskException);
        }
    }

    private void HandleTaskException(Task task)
    {
        if (task is { IsFaulted: true, Exception: not null })
        {
            if (task.Exception.InnerExceptions.Count == 1)
            {
                _unhandledExceptionHandler.Handle("async-event", task.Exception.InnerExceptions[0]);
            }
            else
            {
                _unhandledExceptionHandler.Handle("async-event", task.Exception);
            }
        }
    }

    private Event GetOrCreateEvent(string name)
    {
        if (!_events.TryGetValue(name, out var @event))
        {
            _events[name] = @event = new Event(name);
        }

        return @event;
    }

    [DebuggerHidden]
    private object? InnerInvoke(EventContext context, Event @event, object? defaultResult)
    {
        object? result = null;
        object? explicitDefaultResult = null;
        Task? taskResult = null;

        foreach (var targetSite in @event.TargetSites)
        {
            targetSite.Target ??= _serviceProvider.GetService(targetSite.TargetType);

            // System is not loaded. Skip target site
            if (targetSite.Target == null)
            {
                continue;
            }

            var targetResult = targetSite.Invoke(targetSite.Target, context);

            if (targetResult is Task task)
            {
                HandleTask(task);

                if (defaultResult is bool)
                {
                    if (task is Task<bool> { IsCompletedSuccessfully: true } boolTask)
                    {
                        targetResult = MethodResult.From(boolTask.Result);
                    }
                    else
                    {
                        // The task has no bool value, so it must not override the result of another handler.
                        taskResult = task;
                        continue;
                    }
                }
            }

            if (targetResult is null)
            {
                continue;
            }

            // A default result does not override the result of another handler. It is still remembered, so middleware
            // receives the MethodResult of a handler if none of the handlers returned a different value.
            if (IsDefaultResult(targetResult, defaultResult))
            {
                explicitDefaultResult = targetResult;
                continue;
            }

            result = targetResult;
        }

        return result ?? explicitDefaultResult ?? taskResult ?? defaultResult;
    }

    private static bool IsDefaultResult(object targetResult, object? defaultResult)
    {
        // Invokers wrap bool results in a MethodResult, while the default result is the boxed value itself.
        return targetResult is MethodResult methodResult
            ? defaultResult is bool defaultBool && methodResult.Value == defaultBool
            : targetResult.Equals(defaultResult);
    }

    private void ReloadTargetSites(ISystemRegistry systemRegistry)
    {
        foreach (var @event in _events.Values)
        {
            @event.TargetSites.Clear();
            @event.ClearCache();
        }

        LoadTargetSites(systemRegistry);
    }

    private void LoadTargetSites(ISystemRegistry systemRegistry)
    {
        // Find methods with EventAttribute in any loaded system.
        var events = ClassScanner.Create()
            .IncludeTypes(systemRegistry.GetSystemTypes().Span)
            .IncludeNonPublicMembers()
            .ScanMethods<EventAttribute>();

        // Gather event data, compile invoker and add the data to the events collection.
        foreach (var (target, method, attribute) in events)
        {
            if (_logger.IsEnabled(LogLevel.Debug))
            {
                LogAddingEventListener(method.DeclaringType, method.Name);
            }

            var name = attribute.Name ?? method.Name;
            var @event = GetOrCreateEvent(name);

            var (paramCount, paramSources) = GetParameterSources(method);

            var targetSite = CreateTargetSite(target, method, paramSources, paramCount);
            @event.TargetSites.Add(targetSite);
        }
    }

    private static (int paramCount, MethodParameterSource[] paramSources) GetParameterSources(MethodInfo method)
    {
        var paramIndex = 0; // The current pointer in the event arguments array.
        var parameterSources = method.GetParameters()
            .Select(info => new MethodParameterSource(info))
            .ToArray();

        // Determine the source of each parameter.
        foreach (var source in parameterSources)
        {
            var type = source.Info.ParameterType;

            if (typeof(Component).IsAssignableFrom(type))
            {
                // Components are provided by the entity in the arguments array of the event.
                source.ParameterIndex = paramIndex++;
                source.IsComponent = true;
            }
            else if (type.IsValueType || type.IsArray || _defaultParameterTypes.Contains(type) || type.GetCustomAttribute<EventParameterAttribute>() != null)
            {
                // Default types are passed straight through.
                source.ParameterIndex = paramIndex++;
            }
            else
            {
                // Other types are provided trough Dependency Injection.
                source.IsService = true;
            }
        }

        return (paramIndex, parameterSources);
    }

    private TargetSiteData CreateTargetSite(Type target, MethodInfo method, MethodParameterSource[] parameterInfos, int sourceParamCount)
    {
        var compiled = MethodInvokerFactory.Compile(method, parameterInfos);
        var targetSiteName = $"{method.DeclaringType?.FullName}.{method.Name}";

        return new TargetSiteData(target, [DebuggerHidden](instance, eventContext) =>
        {
            try
            {
                var args = eventContext.Arguments;
                // The owner argument of the component events is optional.
                if (sourceParamCount == args.Length ||
                    sourceParamCount == 1 && eventContext.Name is ComponentAddedEvent or ComponentDestroyingEvent)
                {
                    return compiled.Invoke(instance, args, eventContext.EventServices, _entityManager);
                }

                LogEventArgumentsCountMismatch(eventContext.Name, args.Length, targetSiteName,
                    string.Join(", ", method.GetParameters().Select(p => $"{p.ParameterType.Name} {p.Name}")), sourceParamCount);
            }
            catch (Exception ex)
            {
                SampSharpExceptionHandler.HandleException(targetSiteName, ex);
            }

            return null;
        });
    }

    /// <summary>
    /// Creates an invoker for an event which creates and manages the context for the event.
    /// </summary>
    private EventInvokeDelegate CreateEventInvoke(Event @event, object? defaultResult)
    {
        var context = new EventContextImpl(@event.Name, _serviceProvider);

        // In order to chain the middleware from first to last, the middleware must be nested from last to first
        EventDelegate invoke = [DebuggerHidden](ctx) => InnerInvoke(ctx, @event, defaultResult);
        for (var i = @event.Middleware.Count - 1; i >= 0; i--)
        {
            invoke = @event.Middleware[i](invoke);
        }

        var isInvoking = false;

        return [DebuggerHidden](args) =>
        {
            // The context and the middleware hold the state of one invocation. A handler which raises the same event
            // again needs its own, or the handlers which follow it would receive the arguments of the nested event.
            if (isInvoking)
            {
                return CreateEventInvoke(@event, defaultResult)(args);
            }

            isInvoking = true;
            try
            {
                context.SetArguments(args);
                return invoke(context);
            }
            catch (Exception ex)
            {
                SampSharpExceptionHandler.HandleException(@event.Name, ex);
                return null;
            }
            finally
            {
                isInvoking = false;
            }
        };
    }


    private delegate object? EventInvokeDelegate(ReadOnlySpan<object> args);

    private sealed record Event(string Name)
    {
        public List<TargetSiteData> TargetSites { get; } = [];
        public List<Func<EventDelegate, EventDelegate>> Middleware { get; } = [];
        public ConcurrentDictionary<object, EventInvokeDelegate> Cache { get; } = new();

        public void ClearCache()
        {
            Cache.Clear();
        }
    }

    private sealed record NullValue
    {
        public static NullValue Instance { get; } = new();
    }

    private sealed record TargetSiteData(Type TargetType, Func<object, EventContext, object?> Invoke)
    {
        public object? Target { get; set; }
    }

    [LoggerMessage(LogLevel.Debug, "Adding event listener on {Type}.{Method}.")]
    private partial void LogAddingEventListener(Type? type, string method);

    [LoggerMessage(LogLevel.Error,
        "Event \"{EventName}\" argument count mismatch: dispatcher passed {ArgsLength} arg(s), handler {TargetSite}({HandlerParams}) expects {SourceParamCount}")]
    partial void LogEventArgumentsCountMismatch(string eventName, int argsLength, string targetSite, string handlerParams, int sourceParamCount);
}