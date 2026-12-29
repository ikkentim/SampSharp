using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using SampSharp.OpenMp.Core.Std;

namespace SampSharp.OpenMp.Core.Api;

/// <summary>
/// This type represents a pointer to an unmanaged open.mp <see cref="IConfig" /> interface.
/// </summary>
[OpenMpApi(typeof(IExtensible), Lifetime = OpenMpApiLifetime.Server)]
public readonly partial struct IConfig
{
    /// <summary>
    /// Get a variable as a string.
    /// </summary>
    /// <param name="key">The key of the variable.</param>
    /// <returns>The value of the variable or <see langword="null" /> if not found.</returns>
    public partial string? GetString(string key);

    /// <summary>
    /// Get a variable as an integer.
    /// </summary>
    /// <param name="key">The key of the variable.</param>
    /// <returns>A pointer to the value.</returns>
    public partial BlittableRef<int> GetInt(string key);

    /// <summary>
    /// Get a variable as a float.
    /// </summary>
    /// <param name="key">The key of the variable.</param>
    /// <returns>A pointer to the value.</returns>
    public partial BlittableRef<float> GetFloat(string key);

    [OpenMpApiFunction("getStrings")]
    private unsafe partial Size GetStringsImpl(string key, SpanLite<StringView> output);

    private partial Size GetStringsCount(string key);

    /// <summary>
    /// Gets a list of strings.
    /// </summary>
    /// <param name="key">The key of the variable.</param>
    /// <returns>An array containing the string values.</returns>
    public string?[] GetStrings(string key)
    {
        HandleGuard.ThrowIfEmpty(_handle, "IConfig.GetStrings");
        HandleGuard.ThrowIfFreed(_handle, "IConfig.GetStrings");

        unsafe
        {
            var count = GetStringsCount(key);

            if (count.Value == 0)
            {
                return [];
            }

            unsafe
            {
                var ptr = Marshal.AllocHGlobal(count.Value.ToInt32() * sizeof(StringView));

                try
                {
                    var output = new SpanLite<StringView>((StringView*)ptr, count);
                    GetStringsImpl(key, output);

                    var result = new string?[count.Value.ToInt32()];
                    var index = 0;
                    foreach (var value in output.AsSpan())
                    {
                        result[index++] = value;
                    }

                    return result;
                }
                finally
                {
                    Marshal.FreeHGlobal(ptr);
                }
            }
        }
    }

    /// <summary>
    /// Gets the type of a variable.
    /// </summary>
    /// <param name="key">The key of the variable.</param>
    /// <returns>tHE type of the variable.</returns>
    [OpenMpApiFunction("getType")]
    public partial ConfigOptionType GetValueType(string key);

    /// <summary>
    /// Gets the number of bans.
    /// </summary>
    /// <returns>The number of bans.</returns>
    public partial Size GetBansCount();

    /// <summary>
    /// Gets the ban at the specified <paramref name="index" />.
    /// </summary>
    /// <param name="index">The index of the ban.</param>
    /// <returns>The ban entry.</returns>
    /// <exception cref="ArgumentOutOfRangeException">There is no ban at the index.</exception>
    public BanEntry? GetBan(Size index)
    {
        ThrowIfNoBanAt(index);

        unsafe
        {
            return GetBanUnchecked(index);
        }
    }

    /// <summary>
    /// Adds a ban.
    /// </summary>
    /// <param name="entry">The ban entry to add.</param>
    public partial void AddBan(BanEntry entry);

    /// <summary>
    /// Removes a ban.
    /// </summary>
    /// <param name="index">The index of the ban to remove.</param>
    /// <exception cref="ArgumentOutOfRangeException">There is no ban at the index.</exception>
    public void RemoveBan(Size index)
    {
        ThrowIfNoBanAt(index);

        unsafe
        {
            RemoveBanUnchecked(index);
        }
    }

    /// <summary>
    /// Removes a ban.
    /// </summary>
    /// <param name="entry">The ban entry to remove.</param>
    public partial void RemoveBan(BanEntry entry);

    /// <summary>
    /// Writes the bans to the file.
    /// </summary>
    public partial void WriteBans();

    /// <summary>
    /// Reloads the bans.
    /// </summary>
    public partial void ReloadBans();

    /// <summary>
    /// Clears all bans.
    /// </summary>
    public partial void ClearBans();

    /// <summary>
    /// Checks if a ban entry is banned.
    /// </summary>
    /// <param name="entry">The ban entry to check.</param>
    /// <returns><see langword="true" /> if the entry is banned; otherwise, <see langword="false" />.</returns>
    public partial bool IsBanned(BanEntry entry);

    /// <summary>
    /// Get an option name from an alias if available.
    /// </summary>
    /// <param name="alias">The alias to find.</param>
    /// <returns>A pair of bool which is true if the alias is deprecated and a string with the real config name.</returns>
    public (bool, string?) GetNameFromAlias(string alias)
    {
        unsafe
        {
            var pair = GetNameFromAliasNative(alias);
            return (pair.First, pair.Second);
        }
    }

    // open.mp does not check the index of these
    [OpenMpApiFunction("getBan")]
    private unsafe partial BanEntry? GetBanUnchecked(Size index);

    [OpenMpApiFunction("removeBan")]
    [OpenMpApiOverload("_index")]
    private unsafe partial void RemoveBanUnchecked(Size index);

    private void ThrowIfNoBanAt(Size index)
    {
        // unsigned, so a negative index is out of range too
        if ((nuint)index.Value >= (nuint)GetBansCount().Value)
        {
            throw new ArgumentOutOfRangeException(nameof(index), index.Value, "There is no ban at this index.");
        }
    }

    private unsafe partial void EnumOptions(nint callback);

    /// <summary>
    /// Gets all available options and their type.
    /// </summary>
    public IReadOnlyDictionary<string, ConfigOptionType> GetOptions()
    {
        HandleGuard.ThrowIfEmpty(_handle, "IConfig.GetOptions");
        HandleGuard.ThrowIfFreed(_handle, "IConfig.GetOptions");

        var result = new Dictionary<string, ConfigOptionType>();

        Delegate del = (ConfigEnumDelegate)Callback;
        var fnPtr = Marshal.GetFunctionPointerForDelegate(del);

        unsafe
        {
            EnumOptions(fnPtr);
        }

        GC.KeepAlive(del);

        return result;

        bool Callback(StringView value, ConfigOptionType type)
        {
            var str = value.ToString();

            if (str is not null)
            {
                result[str] = type;
            }

            return true;
        }
    }

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    private delegate bool ConfigEnumDelegate(StringView value, ConfigOptionType type);

    /// <summary>
    /// Get a variable as a boolean.
    /// </summary>
    /// <param name="key">The key of the variable.</param>
    /// <returns>A pointer to the value.</returns>
    public partial BlittableRef<bool> GetBool(string key);

    [OpenMpApiFunction("getNameFromAlias")]
    private partial Pair<BlittableBoolean, StringView> GetNameFromAliasNative(string alias);
}
