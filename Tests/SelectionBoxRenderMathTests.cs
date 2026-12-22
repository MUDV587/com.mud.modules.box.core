using NUnit.Framework;
using UnityEngine;

namespace MUD.Modules.SelectionBox.Tests
{
    public sealed class SelectionBoxRenderMathTests
    {
        [Test]
        public void LengthConversions_RespectStrokeSpace()
        {
            Assert.AreEqual(2f, SelectionBoxRenderMath.LengthToPixels(2f, StrokeSpace.ScreenPixels, 50f), 1e-5f);
            Assert.AreEqual(50f, SelectionBoxRenderMath.LengthToPixels(1f, StrokeSpace.WorldUnits, 50f), 1e-5f);
            Assert.AreEqual(0.04f, SelectionBoxRenderMath.LengthFromPixels(2f, StrokeSpace.ScreenPixels, 50f), 1e-5f);
            Assert.AreEqual(3f, SelectionBoxRenderMath.LengthFromPixels(3f, StrokeSpace.WorldUnits, 50f), 1e-5f);
            Assert.AreEqual(-0.04f, SelectionBoxRenderMath.LengthFromPixels(-2f, StrokeSpace.ScreenPixels, 50f), 1e-5f);
        }

        [Test]
        public void Resolve_Dotted_ScreenPixels_ConvertsDashOnce()
        {
            var style = SelectionBoxStyle.DefaultWorld;
            style.StrokeSpace = StrokeSpace.ScreenPixels;
            style.StrokeWidth = 2f;
            style.LineMode = SelectionBoxLineMode.Dotted;

            var r = SelectionBoxMaterial.Resolve(style, new Vector2(1f, 1f), 50f);

            Assert.AreEqual(0.04f, r.DashParams.x, 1e-5f);
            Assert.AreEqual(0.06f, r.DashParams.y, 1e-5f);
        }

        [Test]
        public void Resolve_CornerRadius_WorldXZ_IgnoresStrokeSpace()
        {
            var style = SelectionBoxStyle.DefaultWorld;
            style.StrokeSpace = StrokeSpace.ScreenPixels;
            style.StrokeWidth = 2f;
            style.CornerRadius = 10f;

            var r = SelectionBoxMaterial.Resolve(style, new Vector2(100f, 100f), 50f);

            Assert.AreEqual(10f, r.CornerRadius, 1e-5f);
        }

        [Test]
        public void Resolve_CornerRadius_Screen_DividesByPpu()
        {
            var style = SelectionBoxStyle.DefaultWorld;
            style.StrokeSpace = StrokeSpace.WorldUnits;
            style.CornerRadius = 10f;

            var r = SelectionBoxMaterial.Resolve(style, new Vector2(100f, 100f), 50f, 0f, true);

            Assert.AreEqual(0.2f, r.CornerRadius, 1e-5f);
        }

        [Test]
        public void Resolve_NegativeDashOffset_PreservesSign()
        {
            var style = SelectionBoxStyle.DefaultWorld;
            style.StrokeSpace = StrokeSpace.ScreenPixels;
            style.LineMode = SelectionBoxLineMode.Dashed;
            style.DashLength = 10f;
            style.GapLength = 5f;
            style.DashOffset = -10f;

            var r = SelectionBoxMaterial.Resolve(style, new Vector2(1f, 1f), 50f, -5f);

            Assert.AreEqual(0.2f, r.DashParams.x, 1e-5f);
            Assert.AreEqual(0.1f, r.DashParams.y, 1e-5f);
            Assert.AreEqual(-0.3f, r.DashParams.z, 1e-5f);
        }

        [Test]
        public void AdvanceDash_UsesSharedClock_AndRespectsMode()
        {
            var style = SelectionBoxStyle.DefaultScreen;
            style.LineMode = SelectionBoxLineMode.Dashed;
            style.DashAnimated = true;
            style.DashSpeed = 10f;
            style.DashDirection = -1f;
            style.DashTimeSource = DashTimeSource.UnscaledDeltaTime;

            float a = 0f, b = 123f;
            Assert.IsTrue(SelectionBoxRenderMath.AdvanceDash(ref a, style));
            Assert.IsTrue(SelectionBoxRenderMath.AdvanceDash(ref b, style));
            Assert.AreEqual(a, b, 0.5f, "phase comes from the clock, not from per-renderer accumulation");

            style.DashTimeSource = DashTimeSource.Manual;
            float manual = 5f;
            Assert.IsFalse(SelectionBoxRenderMath.AdvanceDash(ref manual, style));
            Assert.AreEqual(5f, manual);

            style.LineMode = SelectionBoxLineMode.Solid;
            style.DashTimeSource = DashTimeSource.DeltaTime;
            Assert.IsFalse(SelectionBoxRenderMath.AdvanceDash(ref manual, style));
        }
    }
}
