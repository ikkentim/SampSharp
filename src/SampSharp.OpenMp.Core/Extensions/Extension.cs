using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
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

    // The extensibles which are currently freeing a managed extension. Contains duplicates when nested.
    [ThreadStatic]
    private static List<nint>? _freeingFrom;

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
        _unmanagedCounterpart = CreateUnmanaged(id, free, GCHandle.ToIntPtr(handle));
    }

    /// <summary>
    /// Gets a value indicating whether this extension has been disposed.
    /// </summary>
    [MemberNotNullWhen(false, nameof(_gcHandle), nameof(_unmanagedCounterpart))]
    protected bool IsDisposed => !_unmanagedCounterpart.HasValue;

    /// <summary>
    /// Detaches this extension from the extensible it is currently applied to and destroys all resources held by this extension.
    /// </summary>
    /// <exception cref="InvalidOperationException">Thrown if the extensible this extension is added to is freeing one of its extensions.</exception>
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
    /// When overridden in a derived class, performs application-defined tasks associated with freeing, releasing, or resetting unmanaged resources. This method is called once, by the public <see cref="Dispose()" /> method, when the extensible removes or destroys the extension, or by the finalizer.
    /// </summary>
    /// <param name="disposing"><see langword="true" /> if called from <see cref="Dispose()" /> or when the extensible frees the extension; <see langword="false" /> if called from the finalizer.</param>
    protected virtual void Dispose(bool disposing)
    {

    }

    /// <summary>
    /// Finalizes an instance of the <see cref="Extension" /> class.
    /// </summary>
    ~Extension()
    {
        // Theoretically, this should never be called, as one of the unmanaged resources is a GC handle pointing to this
        // object. But just to be sure, we'll free the resources here as well.
        FreeUnmanagedResources();

        Dispose(false);
    }

    /// <summary>
    /// This method is called when the extension is being cleaned up. The extension may be cleaned up because it is
    /// being removed from an extensible or because the extensible is being disposed.
    /// </summary>
    /// <remarks>Extensions cannot be added to or removed from that extensible while this method is running.</remarks>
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
        var handle = GetHandle(ext.Handle);
        var gcHandle = GCHandle.FromIntPtr(handle);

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
        
        return new IExtension(_unmanagedCounterpart.Value);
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
            Delete(_unmanagedCounterpart.Value);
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
            _appliedTo.Value.RemoveExtension(new IExtension(_unmanagedCounterpart.Value));
            _appliedTo = null;
        }
    }

    /// <summary>
    /// Gets a value indicating whether this extension is attached to an extensible.
    /// </summary>
    internal bool IsAttached => _appliedTo.HasValue;

    /// <summary>
    /// Gets a value indicating whether this extension is attached to the specified extensible.
    /// </summary>
    internal bool IsAttachedTo(IExtensible extensible)
    {
        return _appliedTo?.Handle == extensible.Handle;
    }

    /// <summary>
    /// Gets a value indicating whether the specified extensible is in the middle of freeing a managed extension.
    /// </summary>
    internal static bool IsFreeingExtensionOf(IExtensible extensible)
    {
        return _freeingFrom?.Contains(extensible.Handle) == true;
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

        // The unmanaged side is working with the extensions of the extensible until this method returns.
        var extensible = _appliedTo?.Handle;
        if (extensible.HasValue)
        {
            (_freeingFrom ??= []).Add(extensible.Value);
        }

        try
        {
            RunGuarded(Cleanup);

            _appliedTo = null;

            // no need to clean up the unmanaged counterpart - it's already being cleaned up by the caller
            _unmanagedCounterpart = null;

            // When called through Dispose, that method disposes after the extension has been removed.
            if (!_isDisposing)
            {
#pragma warning disable CA1816 // The extensible disposes the extension here, so the finalizer must not do it again.
                GC.SuppressFinalize(this);
#pragma warning restore CA1816
                RunGuarded(() => Dispose(true));
            }
        }
        finally
        {
            // Freed last so the extension can still be looked up while it is being disposed.
            FreeHandle();

            if (extensible.HasValue)
            {
                _freeingFrom!.Remove(extensible.Value);
            }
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

    [LibraryImport("SampSharp", EntryPoint = "ManagedExtensionImpl_create")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    private static partial nint CreateUnmanaged(UID id, nint freePointer, nint handle);

    [LibraryImport("SampSharp", EntryPoint = "ManagedExtensionImpl_delete")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    private static partial void Delete(nint handle);

    [LibraryImport("SampSharp", EntryPoint = "ManagedExtensionImpl_getHandle")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    private static partial nint GetHandle(nint handle);
}