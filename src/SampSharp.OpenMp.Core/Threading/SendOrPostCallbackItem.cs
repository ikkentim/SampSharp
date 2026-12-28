using Microsoft.Extensions.ObjectPool;

namespace SampSharp.OpenMp.Core;

internal sealed class SendOrPostCallbackItem : IDisposable
{
    private readonly ManualResetEvent _asyncWaitHandle = new(false);
    private ExecutionType _executionType;
    private SendOrPostCallback? _method;
    private ObjectPool<SendOrPostCallbackItem>? _pool;
    private object? _state;

    public Exception? Exception { get; private set; }

    public WaitHandle ExecutionCompleteWaitHandle => _asyncWaitHandle;

    public void Dispose()
    {
        _asyncWaitHandle?.Dispose();
        GC.SuppressFinalize(this);
    }

    public void Set(ExecutionType executionType, SendOrPostCallback method, object? state, ObjectPool<SendOrPostCallbackItem>? returnToPool)
    {
        _executionType = executionType;
        _method = method;
        _state = state;
        _pool = returnToPool;
    }

    public void Reset()
    {
        _asyncWaitHandle.Reset();
        Exception = null;
        _method = null;
        _state = null;
        _pool = null;
    }

    public void Execute()
    {
        if (_executionType == ExecutionType.Send)
        {
            try
            {
                _method!(_state);
            }
            catch (Exception e)
            {
                Exception = e;
            }
            finally
            {
                // The sender owns the item from here on. It may already have returned it to the pool and another thread
                // may be using it again, so the item must not be touched after this.
                _asyncWaitHandle.Set();
            }
        }
        else
        {
            try
            {
                _method!(_state);
            }
            finally
            {
                _pool?.Return(this);
            }
        }
    }
}