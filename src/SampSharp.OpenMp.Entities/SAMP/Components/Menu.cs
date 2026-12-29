using System.Numerics;
using SampSharp.OpenMp.Core.Api;

namespace SampSharp.Entities.SAMP;

/// <summary>
/// Represents a component which provides the data and functionality of a menu.
/// </summary>
public class Menu : IdProvider
{
    private readonly IMenusComponent _menus;

    /// <summary>
    /// Initializes a new instance of the <see cref="Menu" /> class.
    /// </summary>
    protected Menu(IMenusComponent menus, IMenu menu, string title) : base(menu.HasValue ? (IIDProvider)menu : default)
    {
        _menus = menus;
        Resource = menu;
        Title = title; // no getter available in IMenu
    }

    private IMenu Resource
    {
        get
        {
            ObjectDisposedException.ThrowIf(!IsComponentAlive, typeof(Menu));
            return field;
        }
    }

    /// <summary>
    /// Gets the title of this menu.
    /// </summary>
    public virtual string Title { get; }

    /// <summary>
    /// Gets the number of columns in this menu.
    /// </summary>
    public virtual int Columns
    {
        get
        {
            unsafe
            {
                return Resource.GetColumnCount();
            }
        }
    }

    /// <summary>
    /// Gets the position of this menu.
    /// </summary>
    public virtual Vector2 Position
    {
        get
        {
            unsafe
            {
                return Resource.GetPosition();
            }
        }
    }

    /// <summary>
    /// Gets the width of the left column in this menu.
    /// </summary>
    public virtual float Col0Width
    {
        get
        {
            unsafe
            {
                return Resource.GetColumnWidths().X;
            }
        }
    }

    /// <summary>
    /// Gets the width of the right column in this menu.
    /// </summary>
    public virtual float Col1Width
    {
        get
        {
            unsafe
            {
                return Resource.GetColumnWidths().Y;
            }
        }
    }

    /// <summary>
    /// Gets or sets the header text of the left column in this menu.
    /// </summary>
    public virtual string Col0Header
    {
        get
        {
            unsafe
            {
                return Resource.GetColumnHeader(0) ?? string.Empty;
            }
        }
        set
        {
            unsafe
            {
                Resource.SetColumnHeader(value, 0);
            }
        }
    }

    /// <summary>
    /// Gets or sets the header text of the right column in this menu.
    /// </summary>
    public virtual string Col1Header
    {
        get
        {
            unsafe
            {
                return Resource.GetColumnHeader(1) ?? string.Empty;
            }
        }
        set
        {
            unsafe
            {
                Resource.SetColumnHeader(value, 1);
            }
        }
    }

    /// <summary>
    /// Gets a value indicating whether this menu accepts input.
    /// </summary>
    public virtual bool IsEnabled
    {
        get
        {
            unsafe
            {
                return Resource.IsEnabled();
            }
        }
    }

    /// <summary>
    /// Gets the number of rows in the left column of this menu.
    /// </summary>
    public virtual int Col0RowCount
    {
        get
        {
            unsafe
            {
                return Resource.GetRowCount(0);
            }
        }
    }

    /// <summary>
    /// Gets the number of rows in the right column of this menu.
    /// </summary>
    public virtual int Col1RowCount
    {
        get
        {
            unsafe
            {
                return Resource.GetRowCount(1);
            }
        }
    }

    /// <summary>
    /// Adds an item to this menu.
    /// </summary>
    /// <param name="col0Text">The text for the left column.</param>
    /// <param name="col1Text">The text for the right column. If this menu only has one column, this parameter is ignored.</param>
    /// <returns>The index of the row this item was added to.</returns>
    /// <remarks>
    /// A maximum of 12 items can be displayed per menu (the 13th appears to the right of the column header, and items beyond that are not displayed). The maximum length of a menu item is 31 characters.
    /// </remarks>
    public virtual int AddItem(string col0Text, string? col1Text = null)
    {
        unsafe
        {
            ArgumentNullException.ThrowIfNull(col0Text);

            if (col1Text == null && Columns == 2)
            {
                throw new ArgumentNullException(nameof(col1Text), "The text for the right column may not be null because this menu has 2 columns.");
            }

            var result = Resource.AddCell(col0Text, 0);

            if (Columns == 2)
            {
                Resource.AddCell(col1Text!, 1);
            }

            return result;
        }
    }

    /// <summary>
    /// Shows this menu for the specified <paramref name="player" />.
    /// </summary>
    /// <param name="player">The player to show this menu to.</param>
    public virtual void Show(Player player)
    {
        ArgumentNullException.ThrowIfNull(player);
        
        unsafe
        {
            Resource.ShowForPlayer(player);
        }
    }

    /// <summary>
    /// Hides this menu for the specified <paramref name="player" />.
    /// </summary>
    /// <param name="player">The player to hide this menu from.</param>
    public virtual void Hide(Player player)
    {
        ArgumentNullException.ThrowIfNull(player);
        
        unsafe
        {
            Resource.HideForPlayer(player);
        }
    }

    /// <summary>
    /// Disables input for this menu, preventing any items from being selected.
    /// </summary>
    public virtual void Disable()
    {
        unsafe
        {
            Resource.Disable();
        }
    }

    /// <summary>
    /// Disables a specific row in this menu for all players. The row will be grayed out and cannot be selected.
    /// </summary>
    /// <param name="row">The index of the row to disable.</param>
    public virtual void DisableRow(int row)
    {
        unsafe
        {
            Resource.DisableRow((byte)row);
        }
    }

    /// <summary>
    /// Checks whether the specified menu row is selectable.
    /// </summary>
    /// <param name="row">The row index.</param>
    /// <returns><see langword="true" /> if enabled; otherwise <see langword="false" />.</returns>
    public virtual bool IsRowEnabled(int row)
    {
        unsafe
        {
            return Resource.IsRowEnabled((byte)row);
        }
    }

    /// <summary>
    /// Gets the text of a specific menu cell.
    /// </summary>
    /// <param name="row">The row index.</param>
    /// <param name="column">The column index.</param>
    /// <returns>The cell text, or <see langword="null" /> if no cell exists at the given coordinates.</returns>
    public virtual string? GetCell(int row, int column)
    {
        unsafe
        {
            return Resource.GetCell((byte)column, (byte)row);
        }
    }

    /// <inheritdoc />
    protected override void OnDestroyComponent()
    {
        unsafe
        {
            if (!Resource.GetExtension<ComponentExtension>().IsOmpEntityDestroyed)
            {
                _menus.AsPool().Release(Id);
            }
        }
    }

    /// <inheritdoc />
    public override string ToString()
    {
        if (!IsComponentAlive)
        {
            return "(Destroyed)";
        }
        return $"(Id: {Id}, Title: {Title})";
    }

    /// <summary>
    /// Performs an implicit conversion from <see cref="Menu" /> to <see cref="IMenu" />.
    /// </summary>
    public static implicit operator IMenu(Menu? menu)
    {
        return menu?.Resource ?? default;
    }
}