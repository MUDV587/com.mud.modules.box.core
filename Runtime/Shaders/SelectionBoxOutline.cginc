#ifndef MUD_SELECTIONBOX_OUTLINE_INCLUDED
#define MUD_SELECTIONBOX_OUTLINE_INCLUDED

// Shared rect-outline math for every SelectionBox shader backend.
// Works in both HLSLPROGRAM (URP) and CGPROGRAM (built-in) passes.

// Signed distance to a rounded rect centered at the origin. Negative inside.
float SelectionBoxSdRoundRect(float2 p, float2 halfSize, float r)
{
    float2 q = abs(p) - halfSize + r;
    return length(max(q, 0.0)) + min(max(q.x, q.y), 0.0) - r;
}

// Arc-length coordinate along the rounded-rect boundary.
// Traversal: bottom-left -> bottom-right -> top-right -> top-left.
float SelectionBoxPerimeterPos(float2 p, float2 halfSize, float r)
{
    float w = halfSize.x * 2.0;
    float h = halfSize.y * 2.0;
    float2 local = p + halfSize;
    float x = local.x;
    float y = local.y;
    r = clamp(r, 0.0, min(halfSize.x, halfSize.y));

    float sx = w - 2.0 * r;
    float sy = h - 2.0 * r;
    const float halfPi = 1.57079632679;
    const float pi = 3.14159265359;
    const float twoPi = 6.28318530718;
    float arc = r * halfPi;

    if (x <= r && y <= r)
    {
        float a = atan2(y - r, x - r);
        a = a < 0.0 ? a + twoPi : a;
        float t = clamp(a - pi, 0.0, halfPi);
        return 2.0 * sx + 2.0 * sy + 3.0 * arc + t * r;
    }
    if (x >= w - r && y <= r)
    {
        float t = clamp(atan2(y - r, x - (w - r)) + halfPi, 0.0, halfPi);
        return sx + t * r;
    }
    if (x >= w - r && y >= h - r)
    {
        float t = clamp(atan2(y - (h - r), x - (w - r)), 0.0, halfPi);
        return sx + arc + sy + t * r;
    }
    if (x <= r && y >= h - r)
    {
        float t = clamp(atan2(y - (h - r), x - r) - halfPi, 0.0, halfPi);
        return 2.0 * sx + sy + 2.0 * arc + t * r;
    }
    if (y <= r) return x - r;
    if (x >= w - r) return sx + arc + (y - r);
    if (y >= h - r) return sx + sy + 2.0 * arc + (w - r - x);
    if (x <= r) return 2.0 * sx + sy + 3.0 * arc + (h - r - y);

    // Interior fallback (outside the stroke ring): nearest side, same traversal order.
    float m = min(min(x, w - x), min(y, h - y));
    const float eps = 1e-4;
    if (m >= y - eps) return x - r;
    if (m >= w - x - eps) return sx + arc + (y - r);
    if (m >= h - y - eps) return sx + sy + 2.0 * arc + (w - r - x);
    return 2.0 * sx + sy + 3.0 * arc + (h - r - y);
}

// Ring alpha for a rounded-rect stroke. uv spans 0..1 over rectSize.
// lineMode: 0 solid, 1 dashed, 2 dotted. Lengths share the rectSize units.
float SelectionBoxOutlineAlpha(float2 uv, float2 rectSize, float strokeWidth, float cornerRadius,
                               float lineMode, float dashLength, float gapLength, float dashOffset, float dashShape)
{
    float sw = max(strokeWidth, 0.0001);
    // Keep the SDF in the rect's own aspect. Expanding size to strokeWidth would stretch the
    // uv mapping into a square and distort rounded corners (and the solid-fill trick that
    // passes strokeWidth = max(w, h)); a stroke wider than the rect simply covers it.
    float2 size = max(rectSize, float2(0.0001, 0.0001));
    float2 halfSize = size * 0.5;
    float2 p = (uv - 0.5) * size;
    float r = clamp(cornerRadius, 0.0, min(halfSize.x, halfSize.y));
    float d = SelectionBoxSdRoundRect(p, halfSize, r);

    float aa = max(fwidth(d), 1e-5);
    float centerDist = abs(d + sw * 0.5);
    float band = 1.0 - smoothstep(sw * 0.5 - aa, sw * 0.5 + aa, centerDist);
    if (lineMode < 0.5) return band;

    float dash = max(dashLength, 0.0001);
    float gap = max(gapLength, 0.0001);
    float period = dash + gap;
    float s = SelectionBoxPerimeterPos(p, halfSize, r);
    float local = s - dashOffset;
    local = local - floor(local / period) * period;

    // Dotted is mode 2; every other non-solid value (Dashed = 1, legacy Custom = 3) is dashed.
    if (lineMode < 1.5 || lineMode > 2.5)
    {
        float aaS = max(fwidth(s), 1e-5);
        float m = smoothstep(-aaS, aaS, local) * smoothstep(-aaS, aaS, dash - local);
        if (dashShape > 0.5)
        {
            // Capsule SDF: exact round caps at both dash ends, wrap-safe and antialiased.
            float y = d + sw * 0.5;
            float x = 0.0;
            if (local > dash)
            {
                float pastEnd = local - dash;
                float toStart = period - local;
                x = pastEnd <= toStart ? pastEnd : -toStart;
            }
            float capDist = sqrt(x * x + y * y);
            float aaC = max(fwidth(capDist), 1e-5);
            m = max(m, 1.0 - smoothstep(sw * 0.5 - aaC, sw * 0.5 + aaC, capDist));
        }
        return band * m;
    }

    float dotLocal = local - period * floor(local / period + 0.5);
    float dc = d + sw * 0.5;
    float d2 = sqrt(dotLocal * dotLocal + dc * dc);
    float aaD = max(fwidth(d2), 1e-5);
    float radius = sw * 0.5;
    return 1.0 - smoothstep(radius - aaD, radius + aaD, d2);
}

#endif
