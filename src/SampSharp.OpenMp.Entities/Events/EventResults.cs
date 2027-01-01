namespace SampSharp.Entities;

/// <summary>
/// Combines the results of the handlers of an event into the result of the event.
/// </summary>
internal ref struct EventResults(object? defaultResult)
{
    private object? _value;
    private object? _explicitDefault;
    private Task? _task;

    public readonly object? Result => _value ?? _explicitDefault ?? _task ?? defaultResult;

    public void Add(object? result)
    {
        if (result is Task task && defaultResult is bool)
        {
            if (task is not Task<bool> { IsCompletedSuccessfully: true } boolTask)
            {
                // The task has no bool value, so it must not override the result of another handler.
                _task = task;
                return;
            }

            result = BoxedBool.From(boolTask.Result);
        }

        if (result is null)
        {
            return;
        }

        // A default result does not override the result of another handler. It is still remembered, so middleware
        // receives the result of a handler if none of the handlers returned a different value.
        if (result.Equals(defaultResult))
        {
            _explicitDefault = result;
        }
        else
        {
            _value = result;
        }
    }
}
