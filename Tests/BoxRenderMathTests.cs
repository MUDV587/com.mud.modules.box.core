using NUnit.Framework;
using UnityEngine;

namespace MUD.Modules.Box.Tests
{
    public sealed class BoxRenderMathTests
    {
        [Test]
        public void LengthConversions_RespectStrokeSpace()
        {
            Assert.AreEqual(2f, BoxRenderMath.LengthToPixels(2f, StrokeSpace.ScreenPixels, 50f), 1e-5f);
            Assert.AreEqual(50f, BoxRenderMath.LengthToPixels(1f, StrokeSpace.WorldUnits, 50f), 1e-5f);
            Assert.AreEqual(0.04f, BoxRenderMath.LengthFromPixels(2f, StrokeSpace.ScreenPixels, 50f), 1e-5f);
            Assert.AreEqual(3f, BoxRenderMath.LengthFromPixels(3f, StrokeSpace.WorldUnits, 50f), 1e-5f);
            Assert.AreEqual(-0.04f, BoxRenderMath.LengthFromPixels(-2f, StrokeSpace.ScreenPixels, 50f), 1e-5f);
        }

        [Test]
        public void Resolve_Dotted_ScreenPixels_ConvertsDashOnce()
        {
            var style = BoxStyle.DefaultWorld;
            style.StrokeSpace = StrokeSpace.ScreenPixels;
            style.StrokeWidth = 2f;
            style.LineMode = BoxLineMode.Dotted;

            var r = BoxMaterial.Resolve(style, new Vector2(1f, 1f), 50f);

            Assert.AreEqual(0.04f, r.DashParams.x, 1e-5f);
            Assert.AreEqual(0.06f, r.DashParams.y, 1e-5f);
        }

        [Test]
        public void Resolve_CornerRadius_WorldXZ_IgnoresStrokeSpace()
        {
            var style = BoxStyle.DefaultWorld;
            style.StrokeSpace = StrokeSpace.ScreenPixels;
            style.StrokeWidth = 2f;
            style.CornerRadius = 10f;

            var r = BoxMaterial.Resolve(style, new Vector2(100f, 100f), 50f);

            Assert.AreEqual(10f, r.CornerRadius, 1e-5f);
        }

        [Test]
        public void Resolve_CornerRadius_Screen_DividesByPpu()
        {
            var style = BoxStyle.DefaultWorld;
            style.StrokeSpace = StrokeSpace.WorldUnits;
            style.CornerRadius = 10f;

            var r = BoxMaterial.Resolve(style, new Vector2(100f, 100f), 50f, 0f, true);

            Assert.AreEqual(0.2f, r.CornerRadius, 1e-5f);
        }

        [Test]
        public void Resolve_NegativeDashOffset_PreservesSign()
        {
            var style = BoxStyle.DefaultWorld;
            style.StrokeSpace = StrokeSpace.ScreenPixels;
            style.LineMode = BoxLineMode.Dashed;
            style.DashLength = 10f;
            style.GapLength = 5f;
            style.DashOffset = -10f;

            var r = BoxMaterial.Resolve(style, new Vector2(1f, 1f), 50f, -5f);

            Assert.AreEqual(0.2f, r.DashParams.x, 1e-5f);
            Assert.AreEqual(0.1f, r.DashParams.y, 1e-5f);
            Assert.AreEqual(-0.3f, r.DashParams.z, 1e-5f);
        }

        [Test]
        public void AdvanceDash_UsesSharedClock_AndRespectsMode()
        {
            var style = BoxStyle.DefaultScreen;
            style.LineMode = BoxLineMode.Dashed;
            style.DashAnimated = true;
            style.DashSpeed = 10f;
            style.DashDirection = -1f;
            style.DashTimeSource = DashTimeSource.UnscaledDeltaTime;

            float a = 0f, b = 123f;
            Assert.IsTrue(BoxRenderMath.AdvanceDash(ref a, style));
            Assert.IsTrue(BoxRenderMath.AdvanceDash(ref b, style));
            Assert.AreEqual(a, b, 0.5f, "phase comes from the clock, not from per-renderer accumulation");

            style.DashTimeSource = DashTimeSource.Manual;
            float manual = 5f;
            Assert.IsFalse(BoxRenderMath.AdvanceDash(ref manual, style));
            Assert.AreEqual(5f, manual);

            style.LineMode = BoxLineMode.Solid;
            style.DashTimeSource = DashTimeSource.DeltaTime;
            Assert.IsFalse(BoxRenderMath.AdvanceDash(ref manual, style));
        }
    }
}
