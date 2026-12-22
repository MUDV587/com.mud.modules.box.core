using UnityEngine;

namespace MUD.Modules.SelectionBox
{
    /// <summary>
    /// Camera-facing quad for a screen-pixel rect, in world units at a given distance from the camera.
    /// Shared by every backend that draws a screen-space rect in world space.
    /// </summary>
    public struct SelectionBoxQuad
    {
        public Vector3 Center;
        /// <summary>From the bottom-left corner to the bottom-right corner.</summary>
        public Vector3 Right;
        /// <summary>From the bottom-left corner to the top-left corner.</summary>
        public Vector3 Up;
        public float Width;
        public float Height;

        /// <summary>Rotation that makes a quad's local XY plane face the camera.</summary>
        public Quaternion FacingRotation(Camera cam)
        {
            var up = Up.sqrMagnitude > 1e-12f ? Up.normalized : cam.transform.up;
            return Quaternion.LookRotation(cam.transform.forward, up);
        }

        public static SelectionBoxQuad FromScreenRect(Camera cam, Rect rect, float screenDistance)
        {
            float dist = Mathf.Max(0.01f, screenDistance);
            var bl = cam.ScreenToWorldPoint(new Vector3(rect.xMin, rect.yMin, dist));
            var tl = cam.ScreenToWorldPoint(new Vector3(rect.xMin, rect.yMax, dist));
            var tr = cam.ScreenToWorldPoint(new Vector3(rect.xMax, rect.yMax, dist));
            var br = cam.ScreenToWorldPoint(new Vector3(rect.xMax, rect.yMin, dist));
            var right = br - bl;
            var up = tl - bl;
            return new SelectionBoxQuad
            {
                Center = (bl + tr) * 0.5f,
                Right = right,
                Up = up,
                Width = Mathf.Max(SelectionBoxRenderMath.MinSize, right.magnitude),
                Height = Mathf.Max(SelectionBoxRenderMath.MinSize, up.magnitude),
            };
        }
    }
}
