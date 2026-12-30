namespace SampSharp.Entities.SAMP;

/// <summary>
/// Provides the functionality of a dialog definition with a specialized dialog response struct of type <typeparamref name="TResponse" />.
/// </summary>
/// <typeparam name="TResponse">The type of the specialized response struct.</typeparam>
public interface IDialog<out TResponse> : IDialog where TResponse : struct
{
    /// <summary>
    /// Translates the specified <paramref name="dialogResult" /> to a specialized response of type <typeparamref name="TResponse" />.
    /// </summary>
    /// <param name="dialogResult">The dialog result to translate.</param>
    /// <returns>The translated dialog result.</returns>
    TResponse Translate(DialogResult dialogResult);
}

/// <summary>
/// Provides the functionality of a dialog definition.
/// </summary>
public interface IDialog
{
    /// <summary>
    /// Gets the ID of the dialog, from 0 to 32767. When <see langword="null" />, the next ID of the player is used, counting
    /// from 10000. A client remembers the text in an input field by the ID of the dialog.
    /// </summary>
    int? DialogId => null;

    /// <summary>
    /// Gets the dialog style.
    /// </summary>
    DialogStyle Style { get; }

    /// <summary>
    /// Gets the caption of  the dialog.
    /// </summary>
    string? Caption { get; }

    /// <summary>
    /// Gets the content of the dialog.
    /// </summary>
    string? Content { get; }

    /// <summary>
    /// Gets the text on the left button.
    /// </summary>
    string? Button1 { get; }

    /// <summary>
    /// Gets the text on the right button.
    /// </summary>
    string? Button2 { get; }
}