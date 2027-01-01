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

    [return: NotNullIfNotNull(nameof(defaultValue))]
    public T InvokeAs<T>(string name, T defaultValue, params ReadOnlySpan<object> arguments)
    {
        ArgumentNullException.ThrowIfNull(name);

        if (!_events.TryGetValue(name, out var @event))
        {
            return defaultValue;
        }

        var defaultResult = typeof(T) == typeof(bool)
            ? BoxedBool.From(Unsafe.As<T, bool>(ref defaultValue))
            : (object?)defaultValue;
        var defaultKey = defaultResult ?? NullValue.Instance;
        if (!@event.Cache.TryGetValue(defaultKey, out var invoke))
        {
            invoke = CreateEventInvoke(@event, defaultResult);
            @event.Cache.TryAdd(defaultKey, invoke);
        }

        return ConvertResult(invoke(arguments), defaultValue);
    }

    /// <summary>
    /// Invokes the event like <see cref="Invoke" />, without boxing the arguments. An event with middleware boxes them
    /// anyway, as middleware reads them from the <see cref="EventContext" />.
    /// </summary>
    public void InvokeUnboxed<TArgs>(string name, TArgs arguments) where TArgs : struct, ITuple
    {
        if (!_events.TryGetValue(name, out var @event))
        {
            return;
        }

        if (@event.Middleware.Count > 0)
        {
            Invoke(name, EventDispatcherExtensions.Box(arguments));
            return;
        }

        InnerInvokeUnboxed(@event, null, arguments);
    }

    /// <summary>
    /// Invokes the event like <see cref="InvokeAs{T}" />, without boxing the arguments. An event with middleware boxes them
    /// anyway, as middleware reads them from the <see cref="EventContext" />.
    /// </summary>
    public bool InvokeAsUnboxed<TArgs>(string name, bool defaultValue, TArgs arguments) where TArgs : struct, ITuple
    {
        if (!_events.TryGetValue(name, out var @event))
        {
            return defaultValue;
        }

        if (@event.Middleware.Count > 0)
        {
            return InvokeAs(name, defaultValue, EventDispatcherExtensions.Box(arguments));
        }

        return ConvertResult(InnerInvokeUnboxed(@event, BoxedBool.From(defaultValue), arguments), defaultValue);
    }

    [return: NotNullIfNotNull(nameof(defaultValue))]
    private static T ConvertResult<T>(object? result, T defaultValue)
    {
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
        var results = new EventResults(defaultResult);

        foreach (var targetSite in @event.TargetSites)
        {
            targetSite.Target ??= _serviceProvider.GetService(targetSite.TargetType);

            // System is not loaded. Skip target site
            if (targetSite.Target == null)
            {
                continue;
            }

            var targetResult = targetSite.Invoke(targetSite.Target, context);
            Add(ref results, targetResult);
        }

        return results.Result;
    }

    [DebuggerHidden]
    private object? InnerInvokeUnboxed<TArgs>(Event @event, object? defaultResult, TArgs arguments) where TArgs : struct, ITuple
    {
        var results = new EventResults(defaultResult);

        try
        {
            foreach (var targetSite in @event.TargetSites)
            {
                targetSite.Target ??= _serviceProvider.GetService(targetSite.TargetType);

                // System is not loaded. Skip target site
                if (targetSite.Target != null)
                {
                    Add(ref results, InvokeTargetSite(targetSite, @event.Name, arguments));
                }
            }
        }
        catch (Exception ex)
        {
            SampSharpExceptionHandler.HandleException(@event.Name, ex);
            return null;
        }

        return results.Result;
    }

    [DebuggerHidden]
    private object? InvokeTargetSite<TArgs>(TargetSiteData targetSite, string eventName, TArgs arguments) where TArgs : struct, ITuple
    {
        try
        {
            if (targetSite.ParameterCount != arguments.Length)
            {
                LogArgumentsCountMismatch(targetSite, eventName, arguments.Length);
                return null;
            }

            if (!targetSite.TupleInvokers.TryGetValue(typeof(TArgs), out var invoker))
            {
                invoker = MethodInvokerFactory.CompileTuple<TArgs>(targetSite.Method, targetSite.ParameterSources);
                targetSite.TupleInvokers.TryAdd(typeof(TArgs), invoker);
            }

            return ((Func<object, TArgs, IServiceProvider, IEntityManager?, object?>)invoker)(targetSite.Target!, arguments, _serviceProvider,
                _entityManager);
        }
        catch (Exception ex)
        {
            SampSharpExceptionHandler.HandleException(targetSite.Name, ex);
            return null;
        }
    }

    private void Add(ref EventResults results, object? targetResult)
    {
        if (targetResult is Task task)
        {
            HandleTask(task);

            if (results.DefaultResult is bool)
            {
                if (task is Task<bool> { IsCompletedSuccessfully: true } boolTask)
                {
                    targetResult = BoxedBool.From(boolTask.Result);
                }
                else
                {
                    // The task has no bool value, so it must not override the result of another handler.
                    results.TaskResult = task;
                    return;
                }
            }
        }

        if (targetResult is null)
        {
            return;
        }

        // A default result does not override the result of another handler. It is still remembered, so middleware
        // receives the result of a handler if none of the handlers returned a different value.
        if (targetResult.Equals(results.DefaultResult))
        {
            results.ExplicitDefaultResult = targetResult;
            return;
        }

        results.Value = targetResult;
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

        var targetSite = new TargetSiteData(target, targetSiteName, method, parameterInfos, sourceParamCount);

        targetSite.Invoke = [DebuggerHidden](instance, eventContext) =>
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

                LogArgumentsCountMismatch(targetSite, eventContext.Name, args.Length);
            }
            catch (Exception ex)
            {
                SampSharpExceptionHandler.HandleException(targetSiteName, ex);
            }

            return null;
        };

        return targetSite;
    }

    private void LogArgumentsCountMismatch(TargetSiteData targetSite, string eventName, int argsLength)
    {
        LogEventArgumentsCountMismatch(eventName, argsLength, targetSite.Name,
            string.Join(", ", targetSite.Method.GetParameters().Select(p => $"{p.ParameterType.Name} {p.Name}")), targetSite.ParameterCount);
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

    private sealed record TargetSiteData(Type TargetType, string Name, MethodInfo Method, MethodParameterSource[] ParameterSources,
        int ParameterCount)
    {
        public object? Target { get; set; }
        public Func<object, EventContext, object?> Invoke { get; set; } = null!;

        // The invokers which read the arguments from a tuple, by the type of the tuple.
        public ConcurrentDictionary<Type, Delegate> TupleInvokers { get; } = new();
    }

    private ref struct EventResults(object? defaultResult)
    {
        public readonly object? DefaultResult = defaultResult;
        public object? Value;
        public object? ExplicitDefaultResult;
        public Task? TaskResult;

        public readonly object? Result => Value ?? ExplicitDefaultResult ?? TaskResult ?? DefaultResult;
    }

    [LoggerMessage(LogLevel.Debug, "Adding event listener on {Type}.{Method}.")]
    private partial void LogAddingEventListener(Type? type, string method);

    [LoggerMessage(LogLevel.Error,
        "Event \"{EventName}\" argument count mismatch: dispatcher passed {ArgsLength} arg(s), handler {TargetSite}({HandlerParams}) expects {SourceParamCount}")]
    partial void LogEventArgumentsCountMismatch(string eventName, int argsLength, string targetSite, string handlerParams, int sourceParamCount);
}