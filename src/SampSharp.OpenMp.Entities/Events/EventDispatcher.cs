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
    internal const string ComponentAddedEvent = "OnComponentAdded";
    internal const string ComponentDestroyingEvent = "OnComponentDestroying";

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

        InvokeTargetSites(@event, arguments, null);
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

        return ConvertResult(InvokeTargetSites(@event, arguments, BoxedBool.From(defaultValue)), defaultValue);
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

    // Reports the exception of an asynchronous handler, which nothing else awaits.
    private void ObserveTask(object? result)
    {
        if (result is not Task task)
        {
            return;
        }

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
    private object? InvokeTargetSites(Event @event, EventContext context, object? defaultResult)
    {
        var results = new EventResults(defaultResult);

        foreach (var targetSite in @event.TargetSites)
        {
            if (targetSite.IsLoaded(_serviceProvider))
            {
                var result = targetSite.Invoke(context, _entityManager);
                ObserveTask(result);
                results.Add(result);
            }
        }

        return results.Result;
    }

    [DebuggerHidden]
    private object? InvokeTargetSites<TArgs>(Event @event, TArgs arguments, object? defaultResult) where TArgs : struct, ITuple
    {
        var results = new EventResults(defaultResult);

        try
        {
            foreach (var targetSite in @event.TargetSites)
            {
                if (targetSite.IsLoaded(_serviceProvider))
                {
                    var result = targetSite.Invoke(@event.Name, arguments, _serviceProvider, _entityManager);
                    ObserveTask(result);
                    results.Add(result);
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
            GetOrCreateEvent(name).TargetSites.Add(new EventTargetSite(target, method, _logger));
        }
    }

    /// <summary>
    /// Creates an invoker for an event which creates and manages the context for the event.
    /// </summary>
    private EventInvokeDelegate CreateEventInvoke(Event @event, object? defaultResult)
    {
        var context = new EventContextImpl(@event.Name, _serviceProvider);

        // In order to chain the middleware from first to last, the middleware must be nested from last to first
        EventDelegate invoke = [DebuggerHidden](ctx) => InvokeTargetSites(@event, ctx, defaultResult);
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
        public List<EventTargetSite> TargetSites { get; } = [];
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

    [LoggerMessage(LogLevel.Debug, "Adding event listener on {Type}.{Method}.")]
    private partial void LogAddingEventListener(Type? type, string method);
}