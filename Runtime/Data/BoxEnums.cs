namespace MUD.Modules.Box
{
    /// <summary>Lifecycle of a selection rect. Only Dragging/Confirmed are rendered.</summary>
    public enum BoxState
    {
        Hidden = 0,
        Dragging = 1,
        Confirmed = 2,
        Cancelled = 3,
    }

    /// <summary>
    /// Coordinate space of <see cref="BoxRectData.Rect"/>.
    /// <list type="bullet">
    /// <item><see cref="Screen"/>: Unity screen pixels, origin bottom-left.</item>
    /// <item><see cref="WorldXZ"/>: world-space rect on the XZ ground plane; Rect.x→X, Rect.y→Z, at <c>worldY</c>.</item>
    /// </list>
    /// </summary>
    public enum BoxSpace
    {
        Screen = 0,
        WorldXZ = 1,
    }

    /// <summary>Unit for <see cref="BoxStyle.StrokeWidth"/> and dash lengths.</summary>
    public enum StrokeSpace
    {
        ScreenPixels = 0,
        WorldUnits = 1,
    }

    /// <summary>Outline style.</summary>
    public enum BoxLineMode
    {
        Solid = 0,
        Dashed = 1,
        Dotted = 2,
        /// <summary>Behaves exactly like <see cref="Dashed"/>; kept for serialization compatibility.</summary>
        [System.Obsolete("Use Dashed; Custom behaves identically.")]
        Custom = 3,
    }

    /// <summary>End shape of each dash segment.</summary>
    public enum DashShape
    {
        Basic = 0,
        Rounded = 1,
    }

    /// <summary>Clock used to advance animated dashes.</summary>
    public enum DashTimeSource
    {
        DeltaTime = 0,
        UnscaledDeltaTime = 1,
        /// <summary>No automatic advance; only <see cref="BoxStyle.DashOffset"/> is used.</summary>
        Manual = 2,
    }
}
