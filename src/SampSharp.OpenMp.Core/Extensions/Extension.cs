using System.Diagnostics.CodeAnalysis;
using System.Runtime.InteropServices;
using SampSharp.OpenMp.Core.Api;

namespace SampSharp.OpenMp.Core;

/// <summary>
/// Represents a base class for managed extensions which can be attached to extensible open.mp entities. The implementation must have an <c>[Extension(...)]</c> attribute.
/// </summary>
public abstract partial class Extension : IDisposable
{
    // Must keep a reference to this delegate to prevent it from being garbage collected
    // ReSharper disable once PrivateFieldCanBeConvertedToLocalVariable
    private readonly Action _free;
    private IExtensible? _appliedTo;
    private GCHandle? _gcHandle;

    private nint? _unmanagedCounterpart;
    private bool _isFreeing;
    private bool _isDisposing;

    /// <summary>
    /// Initializes a new instance of the <see cref="Extension" /> class.
    /// </summary>
    protected Extension()
    {
        _free = FreeExtension;
        var id = ExtensionIdProvider.GetId(GetType());
        var free = Marshal.GetFunctionPointerForDelegate(_free);
        var handle = GCHandle.Alloc(this, GCHandleType.Normal);

        _gcHandle = handle;
        unsafe
        {
            _unmanagedCounterpart = CreateUnmanaged(id, free, GCHandle.ToIntPtr(handle));
        }
    }

    /// <summary>
    /// Gets a value indicating whether this extension has been disposed.
    /// </summary>
    [MemberNotNullWhen(false, nameof(_gcHandle), nameof(_unmanagedCounterpart))]
    protected bool IsDisposed => !_unmanagedCounterpart.HasValue;

    /// <summary>
    /// Detaches this extension from the extensible it is currently applied to and destroys all resources held by this extension.
    /// </summary>
    public void Dispose()
    {
        // While the unmanaged side is freeing the extension it owns the unmanaged counterpart, so a call from Cleanup
        // must not remove or delete it again.
        if (IsDisposed || _isFreeing || _isDisposing)
        {
            return;
        }

        _isDisposing = true;

        try
        {
            Detach();

            FreeUnmanagedResources();
            GC.SuppressFinalize(this);

            Dispose(true);
        }
        finally
        {
            _isDisposing = false;
        }
    }

    /// <summary>
    /// When overridden in a derived class, performs application-defined tasks associated with freeing, releasing, or resetting unmanaged resources. This method is called once, by the public <see cref="Dispose()" /> method or when the extensible removes or destroys the extension.
    /// </summary>
    /// <param name="disposing">Always <see langword="true" />. An extension has no finalizer: it is kept alive until it is disposed or freed by the extensible.</param>
    protected virtual void Dispose(bool disposing)
    {

    }

    /// <summary>
    /// This method is called when the extension is being cleaned up. The extension may be cleaned up because it is
    /// being removed from an extensible or because the extensible is being disposed.
    /// </summary>
    /// <remarks>
    /// Do not add extensions to, or remove them from, that extensible in this method or in <see cref="Dispose(bool)" />. open.mp is still
    /// using its list of extensions at that point, and changing it can corrupt memory.
    /// </remarks>
    protected virtual void Cleanup()
    {
    }

    /// <summary>
    /// Gets the managed extension counterpart of the specified unmanaged extension.
    /// </summary>
    /// <param name="ext">The unmanaged extension.</param>
    /// <returns>The managed extension or <see langword="null" /> if the unmanaged extension is in an invalid state.</returns>
    internal static Extension? Get(IExtension ext)
    {
        nint handle;
        unsafe
        {
            handle = GetHandle(ext.Handle);
        }

        GCHandle gcHandle;
        gcHandle = GCHandle.FromIntPtr(handle);

        if (!gcHandle.IsAllocated)
        {
            return null;
        }

        return gcHandle.Target as Extension;
    }

    /// <summary>
    /// Gets a pointer to the unmanaged counterpart of this extension.
    /// </summary>
    /// <returns>A pointer.</returns>
    internal IExtension GetUnmanaged()
    {
        ObjectDisposedException.ThrowIf(IsDisposed, GetType());
        
        unsafe
        {
            return new IExtension(_unmanagedCounterpart.Value);
        }
    }

    /// <summary>
    /// Frees all unmanaged resources held by this extension.
    /// </summary>
    private void FreeUnmanagedResources()
    {
        FreeUnmanagedCounterpart();
        FreeHandle();
    }

    /// <summary>
    /// Free the unmanaged counterpart of this extension.
    /// </summary>
    private void FreeUnmanagedCounterpart()
    {
        if (_unmanagedCounterpart.HasValue)
        {
            unsafe
            {
                Delete(_unmanagedCounterpart.Value);
            }
            _unmanagedCounterpart = null;
            _appliedTo = null;
        }
    }

    /// <summary>
    /// Frees the GC handle held by this extension.
    /// </summary>
    private void FreeHandle()
    {
        if (_gcHandle.HasValue)
        {
            _gcHandle.Value.Free();

            _gcHandle = null;
        }
    }

    /// <summary>
    /// Removes the extension from the extensible it is currently applied to.
    /// </summary>
    private void Detach()
    {
        if (_appliedTo.HasValue && _unmanagedCounterpart.HasValue)
        {
            unsafe
            {
                _appliedTo.Value.RemoveExtension(new IExtension(_unmanagedCounterpart.Value));
            }

            _appliedTo = null;
        }
    }

    /// <summary>
    /// Gets a value indicating whether this extension is attached to an extensible.
    /// </summary>
    internal bool IsAttached => _appliedTo.HasValue;

    /// <summary>
    /// Gets a value indicating whether the unmanaged side is freeing, or has freed, this extension.
    /// </summary>
    internal bool IsFreeing => _isFreeing;

    /// <summary>
    /// Gets a value indicating whether this extension is attached to the specified extensible.
    /// </summary>
    internal bool IsAttachedTo(IExtensible extensible)
    {
        return _appliedTo?.Handle == extensible.Handle;
    }

    /// <summary>
    /// Attaches the extension to the specified extensible.
    /// </summary>
    /// <param name="extensible">The extensible entity to attach this extension to.</param>
    /// <exception cref="InvalidOperationException">
    /// Thrown if this extension was already attached to another
    /// entity.
    /// </exception>
    internal void Attach(IExtensible extensible)
    {
        if (_appliedTo.HasValue)
        {
            throw new InvalidOperationException("Can only apply to one extensible");
        }

        _appliedTo = extensible;
    }

    /// <summary>
    /// Entry-point from the unmanaged side to free the extension.
    /// </summary>
    private void FreeExtension()
    {
        _isFreeing = true;

        try
        {
            RunGuarded(Cleanup);

            _appliedTo = null;

            // no need to clean up the unmanaged counterpart - it's already being cleaned up by the caller
            _unmanagedCounterpart = null;

            // When called through Dispose, that method disposes after the extension has been removed.
            if (!_isDisposing)
            {
#pragma warning disable CA1816 // The extensible disposes the extension here, as Dispose() would.
                GC.SuppressFinalize(this);
#pragma warning restore CA1816
                RunGuarded(() => Dispose(true));
            }
        }
        finally
        {
            // Freed last so the extension can still be looked up while it is being disposed.
            FreeHandle();
        }
    }

    private void RunGuarded(Action action)
    {
        try
        {
            action();
        }
        catch (Exception e)
        {
            SampSharpExceptionHandler.HandleException($"{GetType().FullName}.FreeExtension", e);
        }
    }

    [DllImport("SampSharp", CallingConvention = CallingConvention.Cdecl, EntryPoint = "ManagedExtensionImpl_create", ExactSpelling = true)]
    private static unsafe extern nint CreateUnmanaged(UID id, nint freePointer, nint handle);

    [DllImport("SampSharp", CallingConvention = CallingConvention.Cdecl, EntryPoint = "ManagedExtensionImpl_delete", ExactSpelling = true)]
    private static unsafe extern void Delete(nint handle);

    [DllImport("SampSharp", CallingConvention = CallingConvention.Cdecl, EntryPoint = "ManagedExtensionImpl_getHandle", ExactSpelling = true)]
    private static unsafe extern nint GetHandle(nint handle);
}