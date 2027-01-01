using System.Collections;

namespace SampSharp.Entities;

/// <summary>
/// Enumerates the components of the type <typeparamref name="T" /> without copying them into an array. Components of this
/// type cannot be added or destroyed while they are enumerated.
/// </summary>
/// <typeparam name="T">The type of the components.</typeparam>
public readonly struct ComponentEnumerable<T> : IEnumerable<T> where T : Component
{
    private readonly ComponentTypeList? _list;

    internal ComponentEnumerable(ComponentTypeList? list)
    {
        _list = list;
    }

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
    /// Enumerates the components of a <see cref="ComponentEnumerable{T}" />.
    /// </summary>
    public struct Enumerator : IEnumerator<T>
    {
        private readonly ComponentTypeList? _list;
        private readonly int _version;
        private ComponentNode? _next;
        private T? _current;

        internal Enumerator(ComponentTypeList? list)
        {
            _list = list;
            _version = list?.Version ?? 0;
            _next = list?.First;
        }

        /// <inheritdoc />
        public readonly T Current => _current!;

        readonly object IEnumerator.Current => Current;

        /// <inheritdoc />
        /// <exception cref="InvalidOperationException">A component was added or destroyed during enumeration.</exception>
        public bool MoveNext()
        {
            if (_list != null && _list.Version != _version)
            {
                throw new InvalidOperationException("Components were added or destroyed during enumeration.");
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
