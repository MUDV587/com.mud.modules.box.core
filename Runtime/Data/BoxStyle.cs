using UnityEngine;

namespace MUD.Modules.Box
{
    /// <summary>
    /// Unified appearance for every renderer. Opacity multiplies both fill and stroke alpha.
    /// CornerRadius is in the rect's own units (screen px for Screen, world units for WorldXZ); it is clamped to half the smaller side.
    /// </summary>
    public struct BoxStyle
    {
        public Color FillColor;
        public bool FillEnabled;

        public Color StrokeColor;
        public bool StrokeEnabled;
        public float StrokeWidth;
        /// <summary>Fill edge offset from the stroke's inner edge (same units as <see cref="StrokeWidth"/>): 0 touches, negative overlaps, positive gaps.</summary>
        public float StrokeOffset;
        public StrokeSpace StrokeSpace;
        public BoxLineMode LineMode;

        // Dash (lengths share StrokeSpace; DashScale multiplies length+gap)
        public float DashLength;
        public float GapLength;
        public float DashOffset;
        public float DashScale;

        public DashShape DashShape;

        // Dash animation
        public bool DashAnimated;
        public float DashSpeed;      // dash units per second; negative reverses
        public float DashDirection;  // +1 or -1
        public DashTimeSource DashTimeSource;

        public float CornerRadius;
        public float OpacityMultiplier; // default 1; clamped to [0,1]

        public static BoxStyle DefaultScreen => new BoxStyle
        {
            FillEnabled = true,
            FillColor = new Color(0.2f, 0.7f, 1f, 0.12f),
            StrokeEnabled = true,
            StrokeColor = new Color(0.2f, 0.7f, 1f, 1f),
            StrokeWidth = 2f,
            StrokeSpace = StrokeSpace.ScreenPixels,
            LineMode = BoxLineMode.Solid,
            DashLength = 8f,
            GapLength = 4f,
            DashOffset = 0f,
            DashScale = 1f,
            DashAnimated = false,
            DashSpeed = 24f,
            DashDirection = 1f,
            DashTimeSource = DashTimeSource.UnscaledDeltaTime,
            CornerRadius = 0f,
            OpacityMultiplier = 1f,
        };

        public static BoxStyle DefaultWorld => new BoxStyle
        {
            FillEnabled = true,
            FillColor = new Color(0.2f, 0.7f, 1f, 0.10f),
            StrokeEnabled = true,
            StrokeColor = new Color(0.2f, 0.9f, 1f, 1f),
            StrokeWidth = 0.03f,
            StrokeSpace = StrokeSpace.WorldUnits,
            LineMode = BoxLineMode.Solid,
            DashLength = 0.25f,
            GapLength = 0.12f,
            DashOffset = 0f,
            DashScale = 1f,
            DashAnimated = false,
            DashSpeed = 0.5f,
            DashDirection = 1f,
            DashTimeSource = DashTimeSource.UnscaledDeltaTime,
            CornerRadius = 0f,
            OpacityMultiplier = 1f,
        };

        public BoxStyle WithOpacity(float opacity)
        {
            var copy = this;
            copy.OpacityMultiplier = Mathf.Clamp01(opacity);
            return copy;
        }
    }
}
