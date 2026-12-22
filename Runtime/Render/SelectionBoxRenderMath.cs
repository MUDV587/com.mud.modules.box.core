using UnityEngine;

namespace MUD.Modules.SelectionBox
{
    /// <summary>Shared geometry/color math so every backend resolves style and space identically.</summary>
    public static class SelectionBoxRenderMath
    {
        public const float MinSize = 0.0001f;

        public static float Clamp01(float v) => v < 0f ? 0f : v > 1f ? 1f : v;

        /// <summary>Apply opacity multiplier to a color's alpha.</summary>
        public static Color WithOpacity(Color c, float opacity)
        {
            c.a *= Clamp01(opacity);
            return c;
        }

        /// <summary>Clamped opacity from style (default styles set 1).</summary>
        public static float ResolveOpacity(in SelectionBoxStyle style) => Clamp01(style.OpacityMultiplier);

        /// <summary>Corner radius clamped to [0, min(w,h)/2].</summary>
        public static float ResolveCornerRadius(in SelectionBoxStyle style, float width, float height)
        {
            float max = 0.5f * Mathf.Min(width, height);
            return Mathf.Clamp(style.CornerRadius, 0f, max < 0f ? 0f : max);
        }

        // ---------- Screen <-> world on XZ ground plane (Y = worldY) ----------

        /// <summary>Intersect a screen pixel with the world XZ plane at <paramref name="worldY"/>. Output XZ.</summary>
        public static bool TryScreenToWorldXZ(Camera cam, Vector2 screen, float worldY, out Vector2 xz)
        {
            xz = Vector2.zero;
            if (cam == null) return false;

            var ray = cam.ScreenPointToRay(new Vector3(screen.x, screen.y, 0f));
            var plane = new Plane(Vector3.up, new Vector3(0f, worldY, 0f));
            if (plane.Raycast(ray, out float enter))
            {
                var p = ray.GetPoint(enter);
                xz = new Vector2(p.x, p.z);
                return true;
            }

            // Fallback: project at a sensible distance, then flatten to the plane.
            float dist = Mathf.Abs(cam.transform.position.y - worldY);
            if (dist < 0.01f) dist = 10f;
            var wp = cam.ScreenToWorldPoint(new Vector3(screen.x, screen.y, dist));
            xz = new Vector2(wp.x, wp.z);
            return true;
        }

        // ---------- Pixel density ----------

        /// <summary>Screen pixels per world unit measured on the XZ plane through <paramref name="worldPos"/>.</summary>
        public static float PixelsPerUnitOnXZ(Camera cam, Vector3 worldPos)
        {
            if (cam == null) return 1f;
            var p0 = cam.WorldToScreenPoint(worldPos);
            // measure 1-unit steps along X and Z; take the larger so a grazing view does not shrink the stroke
            float dx = Vector2.Distance(p0, cam.WorldToScreenPoint(worldPos + Vector3.right));
            float dz = Vector2.Distance(p0, cam.WorldToScreenPoint(worldPos + Vector3.forward));
            float d = Mathf.Max(dx, dz);
            return d > MinSize ? d : 1f;
        }

        /// <summary>Screen pixels per world unit for a camera-facing quad at <paramref name="worldPos"/>.</summary>
        public static float PixelsPerUnitFacingCamera(Camera cam, Vector3 worldPos, float screenDistance)
        {
            if (cam == null) return 1f;
            if (cam.orthographic)
                return Screen.height / Mathf.Max(MinSize, cam.orthographicSize * 2f);

            float dist = Mathf.Abs(Vector3.Dot(worldPos - cam.transform.position, cam.transform.forward));
            if (dist < 0.01f) dist = screenDistance;
            float frustumHeight = 2f * dist * Mathf.Tan(cam.fieldOfView * 0.5f * Mathf.Deg2Rad);
            return frustumHeight > MinSize ? Screen.height / frustumHeight : 1f;
        }

        /// <summary>
        /// Point at arc-length <paramref name="s"/> along a rect's perimeter, starting at the bottom-left
        /// and walking bottom → right → top → left. Negative values wrap.
        /// </summary>
        public static Vector2 PerimeterPoint(Rect rect, float s)
        {
            float w = rect.width, h = rect.height;
            float perimeter = 2f * (w + h);
            if (perimeter <= 0f) return rect.min;

            s %= perimeter;
            if (s < 0f) s += perimeter;

            var p0 = new Vector2(rect.xMin, rect.yMin);
            var p1 = new Vector2(rect.xMax, rect.yMin);
            var p2 = new Vector2(rect.xMax, rect.yMax);
            var p3 = new Vector2(rect.xMin, rect.yMax);

            if (s <= w) return Vector2.Lerp(p0, p1, w > 0f ? s / w : 0f);
            s -= w;
            if (s <= h) return Vector2.Lerp(p1, p2, h > 0f ? s / h : 0f);
            s -= h;
            if (s <= w) return Vector2.Lerp(p2, p3, w > 0f ? s / w : 0f);
            s -= w;
            return Vector2.Lerp(p3, p0, h > 0f ? s / h : 0f);
        }

        /// <summary>
        /// Same traversal as <see cref="PerimeterPoint"/> but with rounded corners of
        /// <paramref name="radius"/> (clamped to half the smaller side).
        /// </summary>
        public static Vector2 RoundedRectPerimeterPoint(Rect rect, float radius, float s)
        {
            float w = rect.width, h = rect.height;
            float r = Mathf.Clamp(radius, 0f, 0.5f * Mathf.Min(w, h));
            if (r <= 0.0001f) return PerimeterPoint(rect, s);

            float sx = w - 2f * r;
            float sy = h - 2f * r;
            float arc = r * 0.5f * Mathf.PI;
            float perimeter = 2f * (sx + sy) + 4f * arc;
            if (perimeter <= 0f) return rect.min;

            s %= perimeter;
            if (s < 0f) s += perimeter;

            // bottom straight, bottom-right arc, right, top-right arc, top, top-left arc, left, bottom-left arc
            if (s <= sx) return new Vector2(rect.xMin + r + s, rect.yMin);
            s -= sx;
            float cx = rect.xMax - r, cy = rect.yMin + r;
            if (s <= arc) return ArcPoint(cx, cy, r, -0.5f * Mathf.PI + s / r);
            s -= arc;
            if (s <= sy) return new Vector2(rect.xMax, rect.yMin + r + s);
            s -= sy;
            cx = rect.xMax - r; cy = rect.yMax - r;
            if (s <= arc) return ArcPoint(cx, cy, r, s / r);
            s -= arc;
            if (s <= sx) return new Vector2(rect.xMax - r - s, rect.yMax);
            s -= sx;
            cx = rect.xMin + r; cy = rect.yMax - r;
            if (s <= arc) return ArcPoint(cx, cy, r, 0.5f * Mathf.PI + s / r);
            s -= arc;
            if (s <= sy) return new Vector2(rect.xMin, rect.yMax - r - s);
            s -= sy;
            cx = rect.xMin + r; cy = rect.yMin + r;
            return ArcPoint(cx, cy, r, Mathf.PI + s / r);
        }

        private static Vector2 ArcPoint(float cx, float cy, float radius, float angle)
            => new Vector2(cx + radius * Mathf.Cos(angle), cy + radius * Mathf.Sin(angle));

        /// <summary>Perimeter of a rect with rounded corners of <paramref name="radius"/>.</summary>
        public static float RoundedRectPerimeterLength(Rect rect, float radius)
        {
            float r = Mathf.Clamp(radius, 0f, 0.5f * Mathf.Min(rect.width, rect.height));
            return 2f * (rect.width + rect.height) - (8f - 2f * Mathf.PI) * r;
        }

        /// <summary>Convert a StrokeSpace length to screen pixels (WorldUnits multiplied by pixelsPerUnit).</summary>
        public static float LengthToPixels(float value, StrokeSpace space, float pixelsPerUnit)
        {
            if (space == StrokeSpace.WorldUnits && pixelsPerUnit > MinSize) return value * pixelsPerUnit;
            return value;
        }

        /// <summary>Convert a StrokeSpace length to world/rect units (ScreenPixels divided by pixelsPerUnit). Keeps sign; use for offsets.</summary>
        public static float LengthFromPixels(float value, StrokeSpace space, float pixelsPerUnit)
        {
            if (space == StrokeSpace.ScreenPixels && pixelsPerUnit > MinSize) return value / pixelsPerUnit;
            return value;
        }

        /// <summary>
        /// Advance an animated dash offset (in StrokeSpace units) for this frame.
        /// The phase is derived from a shared clock, so every box animates in sync and overlapping
        /// boxes never fill each other's gaps. No-op for solid lines, disabled animation, or Manual time.
        /// </summary>
        public static bool AdvanceDash(ref float animOffset, in SelectionBoxStyle style)
        {
            if (style.LineMode == SelectionBoxLineMode.Solid || !style.DashAnimated) return false;
            if (style.DashTimeSource == DashTimeSource.Manual) return false;
            float time = style.DashTimeSource == DashTimeSource.UnscaledDeltaTime ? Time.unscaledTime : Time.time;
            float direction = style.DashDirection < 0f ? -1f : 1f;
            animOffset = time * style.DashSpeed * direction;
            return true;
        }
    }
}
