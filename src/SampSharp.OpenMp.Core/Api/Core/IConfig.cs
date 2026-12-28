using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using SampSharp.OpenMp.Core.Std;

namespace SampSharp.OpenMp.Core.Api;

/// <summary>
/// This type represents a pointer to an unmanaged open.mp <see cref="IConfig" /> interface.
/// </summary>
[OpenMpApi(typeof(IExtensible))]
public readonly partial struct IConfig
{
    /// <summary>
    /// Get a variable as a string.
    /// </summary>
    /// <param name="key">The key of the variable.</param>
    /// <returns>The value of the variable or <see langword="null" /> if not found.</returns>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial string? GetString(string key);

    /// <summary>
    /// Get a variable as an integer.
    /// </summary>
    /// <param name="key">The key of the variable.</param>
    /// <returns>A pointer to the value.</returns>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial BlittableRef<int> GetInt(string key);

    /// <summary>
    /// Get a variable as a float.
    /// </summary>
    /// <param name="key">The key of the variable.</param>
    /// <returns>A pointer to the value.</returns>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial BlittableRef<float> GetFloat(string key);

    [OpenMpApiFunction("getStrings")]
    private unsafe partial Size GetStringsImpl(string key, SpanLite<StringView> output);

    private unsafe partial Size GetStringsCount(string key);

    /// <summary>
    /// Gets a list of strings.
    /// </summary>
    /// <param name="key">The key of the variable.</param>
    /// <returns>An array containing the string values.</returns>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe string?[] GetStrings(string key)
    {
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
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    [OpenMpApiFunction("getType")]
    public unsafe partial ConfigOptionType GetValueType(string key);

    /// <summary>
    /// Gets the number of bans.
    /// </summary>
    /// <returns>The number of bans.</returns>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial Size GetBansCount();

    /// <summary>
    /// Gets the ban at the specified <paramref name="index" />.
    /// </summary>
    /// <param name="index">The index of the ban.</param>
    /// <returns>The ban entry.</returns>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial BanEntry? GetBan(Size index);

    /// <summary>
    /// Adds a ban.
    /// </summary>
    /// <param name="entry">The ban entry to add.</param>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial void AddBan(BanEntry entry);

    /// <summary>
    /// Removes a ban.
    /// </summary>
    /// <param name="index">The index of the ban to remove.</param>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    [OpenMpApiOverload("_index")]
    public unsafe partial void RemoveBan(Size index);

    /// <summary>
    /// Removes a ban.
    /// </summary>
    /// <param name="entry">The ban entry to remove.</param>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial void RemoveBan(BanEntry entry);

    /// <summary>
    /// Writes the bans to the file.
    /// </summary>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial void WriteBans();

    /// <summary>
    /// Reloads the bans.
    /// </summary>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial void ReloadBans();

    /// <summary>
    /// Clears all bans.
    /// </summary>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial void ClearBans();

    /// <summary>
    /// Checks if a ban entry is banned.
    /// </summary>
    /// <param name="entry">The ban entry to check.</param>
    /// <returns><see langword="true" /> if the entry is banned; otherwise, <see langword="false" />.</returns>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial bool IsBanned(BanEntry entry);

    private unsafe partial void GetNameFromAlias(string alias, out Pair<BlittableBoolean, StringView> result);

    /// <summary>
    /// Get an option name from an alias if available.
    /// </summary>
    /// <param name="alias">The alias to find.</param>
    /// <returns>A pair of bool which is true if the alias is deprecated and a string with the real config name.</returns>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe (bool, string?) GetNameFromAlias(string alias)
    {
        unsafe
        {
            GetNameFromAlias(alias, out var pair);
            return (pair.First, pair.Second);
        }
    }

    private unsafe partial void EnumOptions(nint callback);

    /// <summary>
    /// Gets all available options and their type.
    /// </summary>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe IReadOnlyDictionary<string, ConfigOptionType> GetOptions()
    {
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

    private delegate bool ConfigEnumDelegate(StringView value, ConfigOptionType type);

    /// <summary>
    /// Get a variable as a boolean.
    /// </summary>
    /// <param name="key">The key of the variable.</param>
    /// <returns>A pointer to the value.</returns>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial BlittableRef<bool> GetBool(string key);
}