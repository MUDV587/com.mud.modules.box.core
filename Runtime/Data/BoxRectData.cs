using UnityEngine;

namespace MUD.Modules.Box
{
    /// <summary>
    /// Axis-aligned rect. In <see cref="BoxSpace.Screen"/>: pixels, origin bottom-left.
    /// In <see cref="BoxSpace.WorldXZ"/>: world units on the XZ plane (Rect.x→X, Rect.y→Z).
    /// </summary>
    public struct BoxRectData
    {
        public BoxState State;
        public BoxSpace Space;
        public Rect Rect;
        public int PointerId;

        /// <summary>Only Dragging and Confirmed states are rendered.</summary>
        public bool IsVisible => State == BoxState.Dragging || State == BoxState.Confirmed;

        public static BoxRectData Hidden => default;

        public static BoxRectData FromPoints(Vector2 start, Vector2 end, BoxSpace space, BoxState state, int pointerId = -1)
        {
            var min = Vector2.Min(start, end);
            var max = Vector2.Max(start, end);
            return new BoxRectData
            {
                State = state,
                Space = space,
                Rect = Rect.MinMaxRect(min.x, min.y, max.x, max.y),
                PointerId = pointerId,
            };
        }
    }
}
