namespace MUD.Modules.Box
{
    /// <summary>Immutable per-frame render input handed to <see cref="IBoxRenderer.Apply"/>.</summary>
    public struct BoxSnapshot
    {
        public BoxRectData Rect;
        public BoxStyle Style;
        public BoxLayering Layering;

        public bool IsVisible => Rect.IsVisible;

        public static BoxSnapshot Hidden => new BoxSnapshot
        {
            Rect = BoxRectData.Hidden,
            Style = BoxStyle.DefaultScreen,
            Layering = BoxLayering.Default,
        };
    }
}
