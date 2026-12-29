using System.Numerics;
using SampSharp.OpenMp.Core.Api;

namespace SampSharp.Entities.SAMP;

/// <summary>
/// Represents a component which provides the data and functionality of a per-player text draw.
/// </summary>
public class PlayerTextDraw : IdProvider
{
    private readonly IPlayerTextDrawData _playerTextDraws;

    /// <summary>
    /// Initializes a new instance of the <see cref="PlayerTextDraw" /> class.
    /// </summary>
    protected PlayerTextDraw(IPlayerTextDrawData playerTextDraws, IPlayerTextDraw playerTextDraw) : base(playerTextDraw.HasValue ? (IIDProvider)playerTextDraw : default)
    {
        _playerTextDraws = playerTextDraws;
        Resource = playerTextDraw;
    }

    private IPlayerTextDraw Resource
    {
        get
        {
            ObjectDisposedException.ThrowIf(!IsComponentAlive, typeof(PlayerTextDraw));
            return field;
        }
    }

    /// <summary>
    /// Gets or sets the size of the letters in this text draw.
    /// </summary>
    public virtual Vector2 LetterSize
    {
        get
        {
            unsafe
            {
                return Resource.GetLetterSize();
            }
        }
        set
        {
            unsafe
            {
                Resource.SetLetterSize(value);
            }
        }
    }

    /// <summary>
    /// Gets or sets the size of this text draw box and clickable area.
    /// </summary>
    public virtual Vector2 TextSize
    {
        get
        {
            unsafe
            {
                return Resource.GetTextSize();
            }
        }
        set
        {
            unsafe
            {
                Resource.SetTextSize(value);
            }
        }
    }

    /// <summary>
    /// Gets or sets the alignment of this text draw.
    /// </summary>
    public virtual TextDrawAlignment Alignment
    {
        get
        {
            unsafe
            {
                return (TextDrawAlignment)Resource.GetAlignment();
            }
        }
        set
        {
            unsafe
            {
                Resource.SetAlignment((TextDrawAlignmentTypes)value);
            }
        }
    }

    /// <summary>
    /// Gets or sets the foreground <see cref="Color" /> of this text draw.
    /// </summary>
    public virtual Color ForeColor
    {
        get
        {
            unsafe
            {
                return Resource.GetLetterColour();
            }
        }
        set
        {
            unsafe
            {
                Resource.SetColour(value);
            }
        }
    }

    /// <summary>
    /// Gets or sets a value indicating whether a box is displayed for this text draw.
    /// </summary>
    public virtual bool UseBox
    {
        get
        {
            unsafe
            {
                return Resource.HasBox();
            }
        }
        set
        {
            unsafe
            {
                Resource.UseBox(value);
            }
        }
    }

    /// <summary>
    /// Gets or sets the <see cref="Color" /> of the box in this text draw.
    /// </summary>
    public virtual Color BoxColor
    {
        get
        {
            unsafe
            {
                Resource.GetBoxColour(out var colour);
                return colour;
            }
        }
        set
        {
            unsafe
            {
                Resource.SetBoxColour(value);
            }
        }
    }

    /// <summary>
    /// Gets or sets the shadow size of this text draw.
    /// </summary>
    public virtual int Shadow
    {
        get
        {
            unsafe
            {
                return Resource.GetShadow();
            }
        }
        set
        {
            unsafe
            {
                Resource.SetShadow(value);
            }
        }
    }

    /// <summary>
    /// Gets or sets the outline size of this text draw.
    /// </summary>
    public virtual int Outline
    {
        get
        {
            unsafe
            {
                return Resource.GetOutline();
            }
        }
        set
        {
            unsafe
            {
                Resource.SetOutline(value);
            }
        }
    }

    /// <summary>
    /// Gets or sets the background <see cref="Color" /> of this text draw.
    /// </summary>
    public virtual Color BackColor
    {
        get
        {
            unsafe
            {
                return Resource.GetBackgroundColour();
            }
        }
        set
        {
            unsafe
            {
                Resource.SetBackgroundColour(value);
            }
        }
    }

    /// <summary>
    /// Gets or sets the font of this text draw.
    /// </summary>
    public virtual TextDrawFont Font
    {
        get
        {
            unsafe
            {
                return (TextDrawFont)Resource.GetStyle();
            }
        }
        set
        {
            unsafe
            {
                Resource.SetStyle((TextDrawStyle)value);
            }
        }
    }

    /// <summary>
    /// Gets or sets a value indicating whether the text of this text draw uses proportional spacing.
    /// </summary>
    public virtual bool Proportional
    {
        get
        {
            unsafe
            {
                return Resource.IsProportional();
            }
        }
        set
        {
            unsafe
            {
                Resource.SetProportional(value);
            }
        }
    }

    /// <summary>
    /// Gets or sets a value indicating whether this text draw is selectable by the player.
    /// </summary>
    public virtual bool Selectable
    {
        get
        {
            unsafe
            {
                return Resource.IsSelectable();
            }
        }
        set
        {
            unsafe
            {
                Resource.SetSelectable(value);
            }
        }
    }

    /// <summary>
    /// Gets or sets the text displayed in this text draw.
    /// </summary>
    public virtual string Text
    {
        get
        {
            unsafe
            {
                return Resource.GetText();
            }
        }
        set
        {
            unsafe
            {
                Resource.SetText(string.IsNullOrEmpty(value) ? "_" : value);
            }
        }
    }

    /// <summary>
    /// Gets or sets the preview model ID displayed in this text draw.
    /// </summary>
    public virtual int PreviewModel
    {
        get
        {
            unsafe
            {
                return Resource.GetPreviewModel();
            }
        }
        set
        {
            unsafe
            {
                Resource.SetPreviewModel(value);
            }
        }
    }

    /// <summary>
    /// Gets or sets the position of this text draw.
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
        set
        {
            unsafe
            {
                Resource.SetPosition(value);
            }
        }
    }

    /// <summary>
    /// Gets or sets the preview model rotation of this text draw.
    /// </summary>
    public virtual Vector3 PreviewRotation
    {
        get
        {
            unsafe
            {
                return Resource.GetPreviewRotation();
            }
        }
        set
        {
            unsafe
            {
                Resource.SetPreviewRotation(value);
            }
        }
    }

    /// <summary>
    /// Gets the preview model zoom of this text draw.
    /// </summary>
    public virtual float PreviewZoom
    {
        get
        {
            unsafe
            {
                return Resource.GetPreviewZoom();
            }
        }
    }

    /// <summary>
    /// Forces this text draw to be re-sent to the player.
    /// </summary>
    public virtual void Restream()
    {
        unsafe
        {
            Resource.Restream();
        }
    }

    /// <summary>
    /// Sets the preview model rotation and zoom of this text draw.
    /// </summary>
    /// <param name="rotation">The rotation of the preview model.</param>
    /// <param name="zoom">The zoom level of the preview model.</param>
    public virtual void SetPreviewRotation(Vector3 rotation, float zoom = 1.0f)
    {
        unsafe
        {
            Resource.SetPreviewRotation(rotation);
            Resource.SetPreviewZoom(zoom);
        }
    }

    /// <summary>
    /// Sets the preview vehicle colors of this text draw.
    /// </summary>
    /// <param name="color1">The primary color of the preview vehicle.</param>
    /// <param name="color2">The secondary color of the preview vehicle.</param>
    public virtual void SetPreviewVehicleColor(int color1, int color2)
    {
        unsafe
        {
            Resource.SetPreviewVehicleColour(color1, color2);
        }
    }

    /// <summary>
    /// Shows this text draw for the player.
    /// </summary>
    public virtual void Show()
    {
        unsafe
        {
            Resource.Show();
        }
    }

    /// <summary>
    /// Hides this text draw for the player.
    /// </summary>
    public virtual void Hide()
    {
        unsafe
        {
            Resource.Hide();
        }
    }

    /// <inheritdoc />
    protected override void OnDestroyComponent()
    {
        unsafe
        {
            if (!Resource.GetExtension<ComponentExtension>().IsOmpEntityDestroyed)
            {
                _playerTextDraws.AsPool().Release(Id);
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
        return $"(Id: {Id}, Text: {Text})";
    }

    /// <summary>
    /// Performs an implicit conversion from <see cref="PlayerTextDraw" /> to <see cref="IPlayerTextDraw" />.
    /// </summary>
    public static implicit operator IPlayerTextDraw(PlayerTextDraw? playerTextDraw)
    {
        return playerTextDraw?.Resource ?? default;
    }
}