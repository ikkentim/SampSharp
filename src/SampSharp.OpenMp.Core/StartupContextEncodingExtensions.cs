using System.Text;
using SampSharp.OpenMp.Core.Std;

namespace SampSharp.OpenMp.Core;

/// <summary>
/// Provides extension methods related to text encoding for the <see cref="IStartupContext" />.
/// </summary>
public static class StartupContextEncodingExtensions
{
    /// <summary>
    /// Sets the encoding which is used to convert strings which are exchanged with open.mp. The default is UTF-8.
    /// </summary>
    /// <param name="context">The startup context.</param>
    /// <param name="encoding">The encoding to use.</param>
    /// <returns>The startup context.</returns>
    /// <remarks>
    /// Use <see cref="EncodingScope.Begin" /> to use another encoding for a part of the code.
    /// </remarks>
    public static IStartupContext UseEncoding(this IStartupContext context, Encoding encoding)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(encoding);

        StringViewMarshaller.Encoding = encoding;

        return context;
    }
}
