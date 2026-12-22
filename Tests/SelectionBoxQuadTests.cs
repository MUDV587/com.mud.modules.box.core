using NUnit.Framework;
using UnityEngine;

namespace MUD.Modules.SelectionBox.Tests
{
    public sealed class SelectionBoxQuadTests
    {
        [Test]
        public void PerimeterPoint_Follows_Edges_And_Wraps()
        {
            var r = new Rect(0f, 0f, 4f, 1f); // perimeter 10: bottom 4, right 1, top 4, left 1

            Assert.AreEqual(new Vector2(0f, 0f), SelectionBoxRenderMath.PerimeterPoint(r, 0f));
            Assert.AreEqual(new Vector2(2f, 0f), SelectionBoxRenderMath.PerimeterPoint(r, 2f));
            Assert.AreEqual(new Vector2(4f, 0f), SelectionBoxRenderMath.PerimeterPoint(r, 4f));
            Assert.AreEqual(new Vector2(4f, 0.5f), SelectionBoxRenderMath.PerimeterPoint(r, 4.5f));
            Assert.AreEqual(new Vector2(4f, 1f), SelectionBoxRenderMath.PerimeterPoint(r, 5f));
            Assert.AreEqual(new Vector2(0f, 1f), SelectionBoxRenderMath.PerimeterPoint(r, 9f));

            Assert.AreEqual(new Vector2(2f, 0f), SelectionBoxRenderMath.PerimeterPoint(r, 12f));
            Assert.AreEqual(new Vector2(2f, 0f), SelectionBoxRenderMath.PerimeterPoint(r, -8f));
        }

        [Test]
        public void PerimeterPoint_Is_Continuous_At_Corners()
        {
            var r = new Rect(1f, 2f, 4f, 1f);
            foreach (float s in new[] { 4f, 5f, 9f, 10f })
            {
                var before = SelectionBoxRenderMath.PerimeterPoint(r, s - 1e-4f);
                var after = SelectionBoxRenderMath.PerimeterPoint(r, s + 1e-4f);
                Assert.Less((before - after).magnitude, 1e-3f, $"discontinuity at s={s}");
            }
        }

        [Test]
        public void Quad_FromScreenRect_Is_Centered_And_Preserves_Aspect()
        {
            var camGo = new GameObject("QuadTestCamera");
            var cam = camGo.AddComponent<Camera>();
            cam.orthographic = true;
            cam.orthographicSize = 5f;
            cam.transform.position = new Vector3(1f, 2f, -10f);
            try
            {
                var rect = new Rect(100f, 50f, 200f, 100f);
                var quad = SelectionBoxQuad.FromScreenRect(cam, rect, 10f);

                Assert.Greater(quad.Width, 0f);
                Assert.AreEqual(2f, quad.Width / quad.Height, 0.01f, "aspect must follow the rect");

                var expectedCenter = cam.ScreenToWorldPoint(new Vector3(rect.center.x, rect.center.y, 10f));
                Assert.Less((quad.Center - expectedCenter).magnitude, 1e-3f);

                var rotation = quad.FacingRotation(cam);
                Assert.Greater(Vector3.Dot(rotation * Vector3.forward, cam.transform.forward), 0.99f);
            }
            finally { Object.DestroyImmediate(camGo); }
        }
    }
}
