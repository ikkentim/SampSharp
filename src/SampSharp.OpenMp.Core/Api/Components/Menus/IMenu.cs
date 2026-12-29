using System.Numerics;

namespace SampSharp.OpenMp.Core.Api;

/// <summary>
/// This type represents a pointer to an unmanaged open.mp <see cref="IMenu" /> interface.
/// </summary>
[OpenMpApi(typeof(IExtensible), typeof(IIDProvider))]
public readonly partial struct IMenu
{
    /// <summary>
    /// Sets the header text for a menu column.
    /// </summary>
    /// <param name="header">The header text to display.</param>
    /// <param name="column">The column index (0 or 1).</param>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    /// <remarks>A menu has at most 2 columns (0 and 1). Other columns are ignored.</remarks>
    public unsafe void SetColumnHeader(string header, byte column)
    {
        if (column >= OpenMpLimits.MenuColumns)
        {
            return;
        }

        unsafe
        {
            SetColumnHeaderUnchecked(header, column);
        }
    }

    [OpenMpApiFunction("setColumnHeader")]
    private unsafe partial void SetColumnHeaderUnchecked(string header, byte column);

    /// <summary>
    /// Adds a cell with text to a menu column.
    /// </summary>
    /// <param name="itemText">The text for the cell.</param>
    /// <param name="column">The column index (0 or 1).</param>
    /// <returns>The row index of the added cell.</returns>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    /// <remarks>A menu has at most 2 columns (0 and 1). For another column no cell is added and -1 is returned.</remarks>
    public unsafe int AddCell(string itemText, byte column)
    {
        if (column >= OpenMpLimits.MenuColumns)
        {
            return -1;
        }

        unsafe
        {
            return AddCellUnchecked(itemText, column);
        }
    }

    [OpenMpApiFunction("addCell")]
    private unsafe partial int AddCellUnchecked(string itemText, byte column);

    /// <summary>
    /// Disables a menu row, making it unselectable.
    /// </summary>
    /// <param name="row">The row index to disable.</param>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial void DisableRow(byte row);

    /// <summary>
    /// Checks if a menu row is enabled.
    /// </summary>
    /// <param name="row">The row index to check.</param>
    /// <returns><c>true</c> if the row is enabled; otherwise, <c>false</c>.</returns>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial bool IsRowEnabled(byte row);

    /// <summary>
    /// Disables the entire menu.
    /// </summary>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial void Disable();

    /// <summary>
    /// Checks if the menu is enabled.
    /// </summary>
    /// <returns><c>true</c> if the menu is enabled; otherwise, <c>false</c>.</returns>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial bool IsEnabled();

    /// <summary>
    /// Gets the position of the menu.
    /// </summary>
    /// <returns>A reference to the menu's position as a <see cref="System.Numerics.Vector2" />.</returns>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial ref Vector2 GetPosition();

    /// <summary>
    /// Gets the number of rows in a menu column.
    /// </summary>
    /// <param name="column">The column index.</param>
    /// <returns>The number of rows in the column.</returns>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    /// <remarks>A menu has at most 2 columns (0 and 1). Other columns have no rows.</remarks>
    public unsafe int GetRowCount(byte column)
    {
        if (column >= OpenMpLimits.MenuColumns)
        {
            return 0;
        }

        unsafe
        {
            return GetRowCountUnchecked(column);
        }
    }

    [OpenMpApiFunction("getRowCount")]
    private unsafe partial int GetRowCountUnchecked(byte column);

    /// <summary>
    /// Gets the number of columns in the menu.
    /// </summary>
    /// <returns>The number of columns (typically 1 or 2).</returns>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial int GetColumnCount();

    /// <summary>
    /// Gets the widths of the menu columns.
    /// </summary>
    /// <returns>A <see cref="System.Numerics.Vector2" /> containing the widths of the columns.</returns>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial Vector2 GetColumnWidths();

    /// <summary>
    /// Gets the header text of a menu column.
    /// </summary>
    /// <param name="column">The column index.</param>
    /// <returns>The header text, or <c>null</c> if not set.</returns>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    /// <remarks>A menu has at most 2 columns (0 and 1). Other columns have no header.</remarks>
    public unsafe string? GetColumnHeader(byte column)
    {
        if (column >= OpenMpLimits.MenuColumns)
        {
            return null;
        }

        unsafe
        {
            return GetColumnHeaderUnchecked(column);
        }
    }

    [OpenMpApiFunction("getColumnHeader")]
    private unsafe partial string? GetColumnHeaderUnchecked(byte column);

    /// <summary>
    /// Gets the text of a menu cell.
    /// </summary>
    /// <param name="column">The column index.</param>
    /// <param name="row">The row index.</param>
    /// <returns>The cell text, or <c>null</c> if empty.</returns>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    /// <remarks>A menu has at most 2 columns (0 and 1). Other columns have no cells.</remarks>
    public unsafe string? GetCell(byte column, byte row)
    {
        if (column >= OpenMpLimits.MenuColumns)
        {
            return null;
        }

        unsafe
        {
            return GetCellUnchecked(column, row);
        }
    }

    [OpenMpApiFunction("getCell")]
    private unsafe partial string? GetCellUnchecked(byte column, byte row);

    /// <summary>
    /// Initializes the menu for a player (called before showing).
    /// </summary>
    /// <param name="player">The player to initialize the menu for.</param>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial void InitForPlayer(IPlayer player);

    /// <summary>
    /// Shows the menu to a player.
    /// </summary>
    /// <param name="player">The player to show the menu to.</param>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial void ShowForPlayer(IPlayer player);

    /// <summary>
    /// Hides the menu from a player.
    /// </summary>
    /// <param name="player">The player to hide the menu from.</param>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial void HideForPlayer(IPlayer player);
}