using UnityEngine;

namespace MUD.Modules.Box
{
    /// <summary>Shader property ids + style→material mapping shared by the shader and URP backends.</summary>
    public static class BoxMaterial
    {
        public const string ShaderName = "MUD/SelectionBox/Rect";

        public static readonly int FillColorId = Shader.PropertyToID("_FillColor");
        public static readonly int StrokeColorId = Shader.PropertyToID("_StrokeColor");
        public static readonly int FillEnabledId = Shader.PropertyToID("_FillEnabled");
        public static readonly int StrokeEnabledId = Shader.PropertyToID("_StrokeEnabled");
        public static readonly int StrokeWidthId = Shader.PropertyToID("_StrokeWidth");
        public static readonly int CornerRadiusId = Shader.PropertyToID("_CornerRadius");
        public static readonly int RectSizeId = Shader.PropertyToID("_RectSize");
        public static readonly int DashParamsId = Shader.PropertyToID("_DashParams");
        public static readonly int DashScaleId = Shader.PropertyToID("_DashScale");
        public static readonly int DashShapeId = Shader.PropertyToID("_DashShape");
        public static readonly int StrokeOffsetId = Shader.PropertyToID("_StrokeOffset");
        public static readonly int ModeId = Shader.PropertyToID("_Mode");
        public static readonly int LineModeId = Shader.PropertyToID("_LineMode");

        /// <summary>Resolve style into shader-ready values for a rendered rect of <paramref name="rectSize"/> (world units).</summary>
        public struct Resolved
        {
            public Color Fill;
            public Color Stroke;
            public float FillEnabled;
            public float StrokeEnabled;
            public float StrokeWidth;   // rect units
            public float StrokeOffset;  // rect units
            public float CornerRadius;  // rect units
            public Vector4 RectSize;
            public Vector4 DashParams;  // length,gap,offset,enabled (rect units)
            public float DashScale;
            public float DashShape;
            public float LineMode;
        }

        /// <summary>
        /// Resolve style into shader-ready values. <paramref name="animOffset"/> is the animated dash phase in
        /// <see cref="BoxStyle.StrokeSpace"/> units, already advanced by the backend (use
        /// <see cref="BoxRenderMath.AdvanceDash"/>). The shader does not advance time itself.
        /// </summary>
        public static Resolved Resolve(in BoxStyle style, Vector2 rectSize, float pixelsPerUnit, float animOffset = 0f, bool screenSpace = false)
        {
            float opacity = BoxRenderMath.ResolveOpacity(style);
            float ppu = pixelsPerUnit > BoxRenderMath.MinSize ? pixelsPerUnit : 1f;
            float sizeX = Mathf.Max(BoxRenderMath.MinSize, rectSize.x);
            float sizeY = Mathf.Max(BoxRenderMath.MinSize, rectSize.y);
            bool px = style.StrokeSpace == StrokeSpace.ScreenPixels;

            Color fill = BoxRenderMath.WithOpacity(style.FillColor, opacity);
            Color stroke = BoxRenderMath.WithOpacity(style.StrokeColor, opacity);

            // stroke width -> rect units
            float strokeWorld = Mathf.Max(0f, style.StrokeWidth) / (px ? ppu : 1f);
            float strokeOffset = style.StrokeOffset / (px ? ppu : 1f);
            // Treat a disabled, transparent or zero-width stroke as invisible so the fill
            // is not inset by a stroke that is not drawn (matches the CPU backends).
            bool strokeVisible = style.StrokeEnabled && stroke.a > 0.001f && strokeWorld > 0.00001f;
            bool fillVisible = style.FillEnabled && fill.a > 0.001f;

            // corner radius is in rect-space units (screen px for Screen, world units for WorldXZ); shader rect units are world units
            float corner = style.CornerRadius / (screenSpace ? ppu : 1f);
            float maxCorner = 0.5f * Mathf.Min(sizeX, sizeY);
            corner = Mathf.Clamp(corner, 0f, maxCorner < 0f ? 0f : maxCorner);

            // dash -> rect units
            bool dashed = style.LineMode != BoxLineMode.Solid;
            float dashLen;
            float gapLen;
            if (style.LineMode == BoxLineMode.Dotted)
            {
                dashLen = strokeWorld;
                gapLen = strokeWorld * 1.5f;
            }
            else
            {
                dashLen = style.DashLength;
                gapLen = style.GapLength;
                if (px) { dashLen /= ppu; gapLen /= ppu; }
            }
            float dashOffset = style.DashOffset + animOffset;
            if (px) dashOffset /= ppu;

            return new Resolved
            {
                Fill = fill,
                Stroke = stroke,
                FillEnabled = fillVisible ? 1f : 0f,
                StrokeEnabled = strokeVisible ? 1f : 0f,
                StrokeWidth = Mathf.Max(0.00001f, strokeWorld),
                StrokeOffset = strokeOffset,
                CornerRadius = corner,
                RectSize = new Vector4(sizeX, sizeY, 0f, 0f),
                DashParams = new Vector4(Mathf.Max(0.0001f, dashLen), Mathf.Max(0.0001f, gapLen), dashOffset, dashed ? 1f : 0f),
                DashScale = Mathf.Max(0.0001f, style.DashScale),
                DashShape = (float)style.DashShape,
                LineMode = (float)style.LineMode,
            };
        }

        public static void Apply(Material material, in Resolved r, float mode)
        {
            material.SetColor(FillColorId, r.Fill);
            material.SetColor(StrokeColorId, r.Stroke);
            material.SetFloat(FillEnabledId, r.FillEnabled);
            material.SetFloat(StrokeEnabledId, r.StrokeEnabled);
            material.SetFloat(StrokeWidthId, r.StrokeWidth);
            material.SetFloat(StrokeOffsetId, r.StrokeOffset);
            material.SetFloat(CornerRadiusId, r.CornerRadius);
            material.SetVector(RectSizeId, r.RectSize);
            material.SetVector(DashParamsId, r.DashParams);
            material.SetFloat(DashScaleId, r.DashScale);
            material.SetFloat(DashShapeId, r.DashShape);
            material.SetFloat(LineModeId, r.LineMode);
            material.SetFloat(ModeId, mode);
        }

        public static void Apply(UnityEngine.MaterialPropertyBlock block, in Resolved r, float mode)
        {
            block.SetColor(FillColorId, r.Fill);
            block.SetColor(StrokeColorId, r.Stroke);
            block.SetFloat(FillEnabledId, r.FillEnabled);
            block.SetFloat(StrokeEnabledId, r.StrokeEnabled);
            block.SetFloat(StrokeWidthId, r.StrokeWidth);
            block.SetFloat(StrokeOffsetId, r.StrokeOffset);
            block.SetFloat(CornerRadiusId, r.CornerRadius);
            block.SetVector(RectSizeId, r.RectSize);
            block.SetVector(DashParamsId, r.DashParams);
            block.SetFloat(DashScaleId, r.DashScale);
            block.SetFloat(DashShapeId, r.DashShape);
            block.SetFloat(LineModeId, r.LineMode);
            block.SetFloat(ModeId, mode);
        }
    }
}



