namespace SampSharp.Entities.SAMP;

// Numbers the dialogs which are shown to a player. A client remembers the text in the input field of a dialog by its ID,
// and a response is only accepted for the ID of the visible dialog, so an ID is not used again.
internal sealed class DialogIdCounter : Component
{
    // The protocol sends the ID as a signed 16 bit number.
    private const int MaxId = short.MaxValue;
    public const int FirstId = 10000;

    private int _next = FirstId;

    /// <summary>
    /// Returns <paramref name="fixedId" />, or the next ID when it is <see langword="null" />.
    /// </summary>
    public int Claim(int? fixedId)
    {
        if (fixedId is { } id)
        {
            ArgumentOutOfRangeException.ThrowIfNegative(id, nameof(IDialog.DialogId));
            ArgumentOutOfRangeException.ThrowIfGreaterThan(id, MaxId, nameof(IDialog.DialogId));
            return id;
        }

        id = _next;
        _next = id == MaxId ? FirstId : id + 1;
        return id;
    }
}
