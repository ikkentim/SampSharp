using System.Globalization;
using System.Linq.Expressions;
using System.Reflection;
using System.Runtime.CompilerServices;
using Microsoft.Extensions.DependencyInjection;

namespace SampSharp.Entities;

/// <summary>
/// Provides a compiler for an invoke method for an instance method with injected dependencies and entity-to-component conversion.
/// </summary>
public static class MethodInvokerFactory
{
    private static readonly MethodInfo _getComponentInfo = typeof(IEntityManager).GetMethod(nameof(IEntityManager.GetComponent),
        BindingFlags.Public | BindingFlags.Instance, null, [typeof(EntityId)], null)!;

    private static readonly MethodInfo _getServiceInfo =
        typeof(MethodInvokerFactory).GetMethod(nameof(GetService), BindingFlags.NonPublic | BindingFlags.Static)!;

    /// <summary>
    /// Compiles the invoker for the specified method.
    /// </summary>
    /// <param name="methodInfo">The method information.</param>
    /// <param name="parameterSources">The sources of the parameters.</param>
    /// <param name="uninvokedReturnValue">The value returned if the method is not invoked when a parameter could not be converted to the correct component.</param>
    /// <returns>The method invoker.</returns>
    public static MethodInvoker Compile(MethodInfo methodInfo, MethodParameterSource[] parameterSources, object? uninvokedReturnValue = null)
    {
        var argsArg = Expression.Parameter(typeof(object[]), "args");

        return Compile<MethodInvoker>(methodInfo, parameterSources, argsArg,
            index => Expression.ArrayIndex(argsArg, Expression.Constant(index)), uninvokedReturnValue);
    }

    /// <summary>
    /// Compiles an invoker which reads the arguments from the fields of a value tuple, so they are not boxed. The tuple
    /// must have an item for every argument of the method, and at most seven.
    /// </summary>
    internal static Func<object, TArgs, IServiceProvider, IEntityManager?, object?> CompileTuple<TArgs>(MethodInfo methodInfo,
        MethodParameterSource[] parameterSources) where TArgs : struct, ITuple
    {
        var argsArg = Expression.Parameter(typeof(TArgs), "args");

        return Compile<Func<object, TArgs, IServiceProvider, IEntityManager?, object?>>(methodInfo, parameterSources, argsArg,
            index => Expression.Field(argsArg, $"Item{index + 1}"), null);
    }

    private static TDelegate Compile<TDelegate>(MethodInfo methodInfo, MethodParameterSource[] parameterSources,
        ParameterExpression argsArg, Func<int, Expression> getArgument, object? uninvokedReturnValue)
    {
        ArgumentNullException.ThrowIfNull(methodInfo);
        ArgumentNullException.ThrowIfNull(parameterSources);

        if (methodInfo.DeclaringType == null)
        {
            throw new ArgumentException("Method must have declaring type", nameof(methodInfo));
        }

        // Input arguments
        var instanceArg = Expression.Parameter(typeof(object), "instance");
        var serviceProviderArg = Expression.Parameter(typeof(IServiceProvider), "serviceProvider");
        var entityManagerArg = Expression.Parameter(typeof(IEntityManager), "entityManager");
        var entityEmpty = Expression.Constant(EntityId.Empty, typeof(EntityId));
        Expression? argsCheckExpression = null;

        var locals = new List<ParameterExpression>();
        var expressions = new List<Expression>();
        var methodArguments = new Expression[parameterSources.Length];

        for (var i = 0; i < parameterSources.Length; i++)
        {
            var source = parameterSources[i];
            var parameterType = source
                .Info.ParameterType;
            if (parameterType.IsByRef)
            {
                throw new NotSupportedException("Reference parameters are not supported");
            }

            if (source.IsComponent)
            {
                // Get component from entity

                // Declare local variables
                var entityArg = Expression.Parameter(typeof(EntityId), $"entity{i}");
                var componentArg = Expression.Parameter(source
                        .Info.ParameterType, $"component{i}");
                var componentNull = Expression.Constant(null, source.Info.ParameterType);

                locals.Add(entityArg);
                locals.Add(componentArg);

                // The argument is either a component itself, or an entity of which the component must be obtained. An
                // argument which is typed as an entity cannot be a component, so it does not need to be boxed to check.
                var argument = getArgument(source.ParameterIndex);
                var isEntity = argument.Type == typeof(EntityId);
                if (!isEntity)
                {
                    argument = Expression.Convert(argument, typeof(object));
                }

                Expression isComponent = isEntity ? Expression.Constant(false) : Expression.TypeIs(argument, typeof(Component));

                // Assign entity from the argument to entity variable.
                var getEntityExpression = Expression.Assign(entityArg,
                    isEntity ? argument : Expression.Condition(isComponent, entityEmpty, Expression.Convert(argument, typeof(EntityId))));
                expressions.Add(getEntityExpression);

                // If entity is not null, convert entity to component. Assign component to component variable.
                var getComponentInfo = _getComponentInfo.MakeGenericMethod(source.Info.ParameterType);
                Expression getFromEntity = Expression.Condition(Expression.Equal(entityArg, entityEmpty), componentNull,
                    Expression.Call(entityManagerArg, getComponentInfo, entityArg));
                var getComponentExpression = Expression.Assign(componentArg,
                    isEntity ? getFromEntity : Expression.Condition(isComponent, Expression.TypeAs(argument, parameterType), getFromEntity));
                expressions.Add(getComponentExpression);

                // If an entity was provided in the args list, the entity must be convertible to the component. Add
                // check for entity to either be null or the component to not be null.
                // A component in the args list must be of the type of the parameter.
                var checkExpression = Expression.OrElse(
                    Expression.AndAlso(Expression.Not(isComponent), Expression.Equal(entityArg, entityEmpty)),
                    Expression.NotEqual(componentArg, componentNull));

                argsCheckExpression = argsCheckExpression == null
                    ? checkExpression
                    : Expression.AndAlso(argsCheckExpression, checkExpression);

                // Add component variable as the method argument.
                methodArguments[i] = componentArg;
            }
            else if (source.IsService)
            {
                // Get service
                var getServiceCall = Expression.Call(_getServiceInfo, serviceProviderArg, Expression.Constant(parameterType, typeof(Type)));
                methodArguments[i] = Expression.Convert(getServiceCall, parameterType);
            }
            else if (source.ParameterIndex >= 0)
            {
                // Pass through. An argument of the type of the parameter needs no conversion.
                var argument = getArgument(source.ParameterIndex);
                if (argument.Type == parameterType)
                {
                    methodArguments[i] = argument;
                    continue;
                }

                // Other arguments are converted as a boxed object; an exact unbox-to-T cast
                // (Expression.Convert(object, T)) only succeeds when the boxed value's
                // runtime type is exactly T. open.mp dispatchers commonly hand us a
                // uint where the [Event] handler signature wants int (and similar
                // numeric mismatches across enums) — for those we route through
                // Convert.ChangeType so a boxed uint → int conversion succeeds.
                var getValue = Expression.Convert(argument, typeof(object));

                if (RequiresPrimitiveConversion(parameterType))
                {
                    var convertMethod = typeof(MethodInvokerFactory).GetMethod(
                        nameof(ConvertNumeric), BindingFlags.NonPublic | BindingFlags.Static)!;
                    var converted = Expression.Call(convertMethod, getValue, Expression.Constant(parameterType, typeof(Type)));
                    methodArguments[i] = Expression.Convert(converted, parameterType);
                }
                else
                {
                    methodArguments[i] = Expression.Convert(getValue, parameterType);
                }
            }
        }

        var service = Expression.Convert(instanceArg, methodInfo.DeclaringType);
        Expression body = Expression.Call(service, methodInfo, methodArguments);

        if (body.Type == typeof(void))
        {
            body = Expression.Block(body, Expression.Constant(null));
        }
        else if (body.Type == typeof(bool))
        {
            var boxMethod = typeof(BoxedBool).GetMethod(nameof(BoxedBool.From))!;
            body = Expression.Call(boxMethod, body);
        }
        else if (body.Type != typeof(object))
        {
            body = Expression.Convert(body, typeof(object));
        }

        if (argsCheckExpression != null)
        {
            body = Expression.Condition(argsCheckExpression, body, Expression.Constant(uninvokedReturnValue, typeof(object)));
        }

        if (locals.Count > 0 || expressions.Count > 0)
        {
            expressions.Add(body);
            body = Expression.Block(locals, expressions);
        }

        var lambda = Expression.Lambda<TDelegate>(body, instanceArg, argsArg, serviceProviderArg, entityManagerArg);

        return lambda.Compile();
    }

    private static object GetService(IServiceProvider serviceProvider, Type type)
    {
        return serviceProvider.GetRequiredService(type);
    }

    /// <summary>
    /// Returns <see langword="true" /> for primitive-numeric / enum types where the
    /// dispatcher might box a value of a different (but assignable) numeric type
    /// (uint↔int, ushort↔int, the enum's underlying type, etc.).
    /// </summary>
    private static bool RequiresPrimitiveConversion(Type t)
    {
        if (t.IsEnum) return true;
        return Type.GetTypeCode(t) is
            TypeCode.SByte or TypeCode.Byte or
            TypeCode.Int16 or TypeCode.UInt16 or
            TypeCode.Int32 or TypeCode.UInt32 or
            TypeCode.Int64 or TypeCode.UInt64 or
            TypeCode.Single or TypeCode.Double or
            TypeCode.Char;
    }

    /// <summary>
    /// Runtime numeric/enum coercion. Same-type pass-through; otherwise routes
    /// through <see cref="Convert.ChangeType(object,Type,IFormatProvider)" />
    /// (or <see cref="Enum.ToObject(Type,object)" /> for enum targets). When
    /// the source isn't <see cref="IConvertible" /> (e.g. a Vector3 mistakenly
    /// landed at an int slot due to dispatcher arg-order mismatch), returns
    /// the value as-is so the outer <see cref="Expression.Convert(Expression,Type)" />
    /// throws an <see cref="InvalidCastException" /> with the actual managed
    /// types — much easier to debug than "Object must implement IConvertible".
    /// </summary>
    private static object? ConvertNumeric(object? value, Type targetType)
    {
        if (value is null) return null;
        var sourceType = value.GetType();
        if (sourceType == targetType) return value;

        if (value is not IConvertible) return value;

        if (targetType.IsEnum)
        {
            var underlying = Enum.GetUnderlyingType(targetType);
            var asUnderlying = sourceType == underlying
                ? value
                : Convert.ChangeType(value, underlying, CultureInfo.InvariantCulture);
            return Enum.ToObject(targetType, asUnderlying);
        }
        return Convert.ChangeType(value, targetType, CultureInfo.InvariantCulture);
    }
}