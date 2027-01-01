using System.Collections;

namespace SampSharp.Entities;

/// <summary>
/// The components of the type <typeparamref name="T" /> of all entities, with the most recently added component first.
/// This is a live view which does not copy the components. Components can be added and destroyed while they are
/// enumerated: added components are not enumerated, and components which are destroyed before they are reached are
/// skipped. Copy the components, for example with <c>ToArray</c>, to keep the current set.
/// </summary>
/// <typeparam name="T">The type of the components.</typeparam>
public readonly struct ComponentCollection<T> : IReadOnlyCollection<T> where T : Component
{
    private readonly ComponentTypeList? _list;

    internal ComponentCollection(ComponentTypeList? list)
    {
        _list = list;
    }

    /// <summary>
    /// Gets the number of components.
    /// </summary>
    public int Count => _list?.Count ?? 0;

    /// <summary>
    /// Gets an enumerator of the components.
    /// </summary>
    public Enumerator GetEnumerator()
    {
        return new Enumerator(_list);
    }

    IEnumerator<T> IEnumerable<T>.GetEnumerator()
    {
        return GetEnumerator();
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }

    /// <summary>
    /// Enumerates the components of a <see cref="ComponentCollection{T}" />.
    /// </summary>
    public struct Enumerator : IEnumerator<T>
    {
        private ComponentNode? _next;
        private T? _current;

        internal Enumerator(ComponentTypeList? list)
        {
            _next = list?.First;
        }

        /// <inheritdoc />
        public readonly T Current => _current!;

        readonly object IEnumerator.Current => Current;

        /// <inheritdoc />
        public bool MoveNext()
        {
            // A removed node still refers to the node which followed it, so the enumeration can continue from there.
            while (_next is { Component: null })
            {
                _next = _next.Next;
            }

            if (_next == null)
            {
                return false;
            }

            _current = (T)_next.Component!;
            _next = _next.Next;
            return true;
        }

        readonly void IDisposable.Dispose()
        {
        }

        void IEnumerator.Reset()
        {
            throw new NotSupportedException();
        }
    }
}
