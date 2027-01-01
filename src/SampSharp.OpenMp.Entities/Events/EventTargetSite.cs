using System.Collections.Concurrent;
using System.Diagnostics;
using System.Reflection;
using System.Runtime.CompilerServices;
using Microsoft.Extensions.Logging;
using SampSharp.OpenMp.Core;

namespace SampSharp.Entities;

/// <summary>
/// A method of a system which handles an event.
/// </summary>
internal sealed partial class EventTargetSite
{
    private readonly Type _systemType;
    private readonly MethodInfo _method;
    private readonly string _name;
    private readonly ILogger _logger;
    private readonly MethodParameterSource[] _parameterSources;
    private readonly int _argumentCount;
    private readonly MethodInvoker _invoker;

    // The invokers which read the arguments from a tuple, by the type of the tuple.
    private readonly ConcurrentDictionary<Type, Delegate> _tupleInvokers = new();

    private object? _target;

    public EventTargetSite(Type systemType, MethodInfo method, ILogger logger)
    {
        _systemType = systemType;
        _method = method;
        _logger = logger;
        _name = $"{method.DeclaringType?.FullName}.{method.Name}";
        (_argumentCount, _parameterSources) = GetParameterSources(method);
        _invoker = MethodInvokerFactory.Compile(method, _parameterSources);
    }

    /// <summary>
    /// Returns whether the system of this method is loaded. The method can only be invoked if it is.
    /// </summary>
    public bool IsLoaded(IServiceProvider serviceProvider)
    {
        _target ??= serviceProvider.GetService(_systemType);
        return _target != null;
    }

    /// <summary>
    /// Invokes the method with the arguments of the context.
    /// </summary>
    [DebuggerHidden]
    public object? Invoke(EventContext context, IEntityManager entityManager)
    {
        try
        {
            var arguments = context.Arguments;

            // The owner argument of the component events is optional.
            var ownerOmitted = _argumentCount == 1 &&
                               context.Name is EventDispatcher.ComponentAddedEvent or EventDispatcher.ComponentDestroyingEvent;

            if (ownerOmitted || AcceptsArgumentCount(context.Name, arguments.Length))
            {
                return _invoker(_target!, arguments, context.EventServices, entityManager);
            }
        }
        catch (Exception ex)
        {
            SampSharpExceptionHandler.HandleException(_name, ex);
        }

        return null;
    }

    /// <summary>
    /// Invokes the method with the items of a tuple as arguments.
    /// </summary>
    [DebuggerHidden]
    public object? Invoke<TArgs>(string eventName, TArgs arguments, IServiceProvider serviceProvider, IEntityManager entityManager)
        where TArgs : struct, ITuple
    {
        try
        {
            if (AcceptsArgumentCount(eventName, arguments.Length))
            {
                return GetTupleInvoker<TArgs>()(_target!, arguments, serviceProvider, entityManager);
            }
        }
        catch (Exception ex)
        {
            SampSharpExceptionHandler.HandleException(_name, ex);
        }

        return null;
    }

    private Func<object, TArgs, IServiceProvider, IEntityManager?, object?> GetTupleInvoker<TArgs>() where TArgs : struct, ITuple
    {
        if (!_tupleInvokers.TryGetValue(typeof(TArgs), out var invoker))
        {
            invoker = _tupleInvokers.GetOrAdd(typeof(TArgs), MethodInvokerFactory.CompileTuple<TArgs>(_method, _parameterSources));
        }

        return (Func<object, TArgs, IServiceProvider, IEntityManager?, object?>)invoker;
    }

    private bool AcceptsArgumentCount(string eventName, int count)
    {
        if (count == _argumentCount)
        {
            return true;
        }

        var parameters = string.Join(", ", _method.GetParameters().Select(p => $"{p.ParameterType.Name} {p.Name}"));
        LogEventArgumentsCountMismatch(eventName, count, _name, parameters, _argumentCount);
        return false;
    }

    private static (int argumentCount, MethodParameterSource[] parameterSources) GetParameterSources(MethodInfo method)
    {
        var argumentIndex = 0; // The current pointer in the event arguments array.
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
                source.ParameterIndex = argumentIndex++;
                source.IsComponent = true;
            }
            else if (type.IsValueType || type.IsArray || type == typeof(string) || type.GetCustomAttribute<EventParameterAttribute>() != null)
            {
                // Default types are passed straight through.
                source.ParameterIndex = argumentIndex++;
            }
            else
            {
                // Other types are provided trough Dependency Injection.
                source.IsService = true;
            }
        }

        return (argumentIndex, parameterSources);
    }

    [LoggerMessage(LogLevel.Error,
        "Event \"{EventName}\" argument count mismatch: dispatcher passed {ArgsLength} arg(s), handler {TargetSite}({HandlerParams}) expects {SourceParamCount}")]
    private partial void LogEventArgumentsCountMismatch(string eventName, int argsLength, string targetSite, string handlerParams,
        int sourceParamCount);
}
