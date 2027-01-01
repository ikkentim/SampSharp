using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace SampSharp.Entities;

/// <summary>
/// Provides functionality for handling events.
/// </summary>
public interface IEventDispatcher
{
    /// <summary>
    /// Adds a middleware to the handler of the event with the specified <paramref name="name" />.
    /// </summary>
    /// <param name="name">The name of the event.</param>
    /// <param name="middleware">The middleware to add to the event.</param>
    void UseMiddleware(string name, Func<EventDelegate, EventDelegate> middleware);

    /// <summary>
    /// Invokes the event with the specified <paramref name="name" /> and <paramref name="arguments" />.
    /// </summary>
    /// <param name="name">The name of the event.</param>
    /// <param name="arguments">The arguments of the event.</param>
    void Invoke(string name, params ReadOnlySpan<object> arguments);

    /// <summary>
    /// Invokes the event with the specified <paramref name="name" /> and <paramref name="arguments" />.
    /// </summary>
    /// <param name="name">The name of the event.</param>
    /// <param name="defaultValue">The default value to be returned in case no event handler returned a result.</param>
    /// <param name="arguments">The arguments of the event.</param>
    /// <typeparam name="T">The type of the return value of the event.</typeparam>
    /// <returns>The result as returned by an event handler or <paramref name="defaultValue" /> if no non-null value was returned.</returns>
    [return: NotNullIfNotNull(nameof(defaultValue))]
    T InvokeAs<T>(string name, T defaultValue, params ReadOnlySpan<object> arguments);

    /// <summary>
    /// Invokes the event with the specified <paramref name="name" /> and the items of <paramref name="arguments" /> as its
    /// arguments, without boxing them. Use this for events which are raised often.
    /// </summary>
    /// <param name="name">The name of the event.</param>
    /// <param name="arguments">The arguments of the event, such as <c>(player, amount)</c>. Use
    /// <see cref="ValueTuple.Create{T1}(T1)" /> for a single argument.</param>
    /// <typeparam name="TArgs">A value tuple of at most seven items.</typeparam>
    /// <exception cref="ArgumentException"><typeparamref name="TArgs" /> is not a value tuple of at most seven items.</exception>
    /// <remarks>
    /// The arguments are boxed anyway if the event has middleware, as middleware reads them from the
    /// <see cref="EventContext" />, or if a handler has a parameter of another type than the argument.
    /// </remarks>
    void InvokeUnboxed<TArgs>(string name, TArgs arguments) where TArgs : struct, ITuple;

    /// <summary>
    /// Invokes the event like <see cref="InvokeUnboxed{TArgs}" /> and returns its result.
    /// </summary>
    /// <param name="name">The name of the event.</param>
    /// <param name="defaultValue">The default value to be returned in case no event handler returned a result.</param>
    /// <param name="arguments">The arguments of the event, such as <c>(player, amount)</c>. Use
    /// <see cref="ValueTuple.Create{T1}(T1)" /> for a single argument.</param>
    /// <typeparam name="TArgs">A value tuple of at most seven items.</typeparam>
    /// <typeparam name="TResult">The type of the return value of the event.</typeparam>
    /// <returns>The result as returned by an event handler or <paramref name="defaultValue" /> if no non-null value was returned.</returns>
    /// <exception cref="ArgumentException"><typeparamref name="TArgs" /> is not a value tuple of at most seven items.</exception>
    /// <remarks>
    /// A <see langword="bool" /> result does not allocate; a result of another value type is boxed.
    /// </remarks>
    [return: NotNullIfNotNull(nameof(defaultValue))]
    TResult InvokeAsUnboxed<TArgs, TResult>(string name, TResult defaultValue, TArgs arguments) where TArgs : struct, ITuple;
}
