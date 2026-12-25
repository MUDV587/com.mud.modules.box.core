using System.Reflection;
using NUnit.Framework;
using UnityEngine;

namespace MUD.Modules.Box.Tests
{
    public sealed class BoxBackendGroupTests
    {
        private const BindingFlags PrivateInstance = BindingFlags.NonPublic | BindingFlags.Instance;

        private sealed class FakeRenderer : MonoBehaviour, IBoxRenderer
        {
            public bool IsVisible { get; private set; }
            public bool IsSupported => true;

            public void SetVisible(bool visible) => IsVisible = visible;
            public void Apply(in BoxSnapshot snapshot) { }
            public bool Supports(BoxFeature feature) => false;
            public void Dispose() { }
        }

        [Test]
        public void SetActive_ShowsOnlyTheSelectedBackend()
        {
            var groupGo = new GameObject("BoxBackendGroupTest");
            var aGo = new GameObject("BoxBackendGroupTestA");
            var bGo = new GameObject("BoxBackendGroupTestB");
            try
            {
                var group = groupGo.AddComponent<BoxBackendGroup>();
                var a = aGo.AddComponent<FakeRenderer>();
                var b = bGo.AddComponent<FakeRenderer>();
                var t = typeof(BoxBackendGroup);
                t.GetField("renderers", PrivateInstance).SetValue(group, new MonoBehaviour[] { a, b });

                t.GetMethod("Awake", PrivateInstance).Invoke(group, null);
                t.GetMethod("OnEnable", PrivateInstance).Invoke(group, null);
                Assert.IsTrue(a.IsVisible);
                Assert.IsFalse(b.IsVisible);

                group.SetActive(1);
                Assert.IsFalse(a.IsVisible);
                Assert.IsTrue(b.IsVisible);

                group.SetActive(0);
                Assert.IsTrue(a.IsVisible);
                Assert.IsFalse(b.IsVisible);
            }
            finally
            {
                Object.DestroyImmediate(groupGo);
                Object.DestroyImmediate(aGo);
                Object.DestroyImmediate(bGo);
            }
        }

        [Test]
        public void OnDisable_Hides_All_Backends_And_OnEnable_Restores_Active()
        {
            var groupGo = new GameObject("BoxBackendGroupDisableTest");
            var aGo = new GameObject("BoxBackendGroupDisableTestA");
            var bGo = new GameObject("BoxBackendGroupDisableTestB");
            try
            {
                var group = groupGo.AddComponent<BoxBackendGroup>();
                var a = aGo.AddComponent<FakeRenderer>();
                var b = bGo.AddComponent<FakeRenderer>();
                var t = typeof(BoxBackendGroup);
                t.GetField("renderers", PrivateInstance).SetValue(group, new MonoBehaviour[] { a, b });
                t.GetMethod("Awake", PrivateInstance).Invoke(group, null);
                t.GetMethod("OnEnable", PrivateInstance).Invoke(group, null);
                group.SetActive(1);

                t.GetMethod("OnDisable", PrivateInstance).Invoke(group, null);
                Assert.IsFalse(a.IsVisible);
                Assert.IsFalse(b.IsVisible);

                t.GetMethod("OnEnable", PrivateInstance).Invoke(group, null);
                Assert.IsFalse(a.IsVisible);
                Assert.IsTrue(b.IsVisible);
            }
            finally
            {
                Object.DestroyImmediate(groupGo);
                Object.DestroyImmediate(aGo);
                Object.DestroyImmediate(bGo);
            }
        }

        [Test]
        public void Duplicate_And_Null_Entries_Are_Ignored()
        {
            var groupGo = new GameObject("BoxBackendGroupDedupeTest");
            var aGo = new GameObject("BoxBackendGroupDedupeTestA");
            var bGo = new GameObject("BoxBackendGroupDedupeTestB");
            try
            {
                var group = groupGo.AddComponent<BoxBackendGroup>();
                var a = aGo.AddComponent<FakeRenderer>();
                var b = bGo.AddComponent<FakeRenderer>();
                var t = typeof(BoxBackendGroup);
                t.GetField("renderers", PrivateInstance).SetValue(group, new MonoBehaviour[] { a, null, a, b });
                t.GetMethod("Awake", PrivateInstance).Invoke(group, null);
                t.GetMethod("OnEnable", PrivateInstance).Invoke(group, null);

                Assert.AreEqual(2, group.Count);
                Assert.IsTrue(a.IsVisible);
                Assert.IsFalse(b.IsVisible);

                group.SetActive(1);
                Assert.IsFalse(a.IsVisible);
                Assert.IsTrue(b.IsVisible);
            }
            finally
            {
                Object.DestroyImmediate(groupGo);
                Object.DestroyImmediate(aGo);
                Object.DestroyImmediate(bGo);
            }
        }
    }
}
