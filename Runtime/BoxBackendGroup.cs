using System.Collections.Generic;
using UnityEngine;

namespace MUD.Modules.Box
{
    /// <summary>Holds several renderer backends and enables exactly one at a time.</summary>
    [AddComponentMenu("MUD/SelectionBox/Box Backend Group")]
    public sealed class BoxBackendGroup : MonoBehaviour
    {
        [SerializeField] private MonoBehaviour[] renderers;
        [SerializeField] private int activeIndex;

        private readonly List<IBoxRenderer> _resolved = new List<IBoxRenderer>();

        public int Count => _resolved.Count;
        public int ActiveIndex => activeIndex;
        public IBoxRenderer Active
        {
            get
            {
                if (_resolved.Count == 0) return null;
                return _resolved[Mathf.Clamp(activeIndex, 0, _resolved.Count - 1)];
            }
        }

        private void Awake() => Resolve();

        /// <summary>Switches the active backend. Only one backend is visible at a time.</summary>
        public void SetActive(int index)
        {
            if (_resolved.Count == 0) Resolve();
            if (_resolved.Count == 0) return;
            activeIndex = Mathf.Clamp(index, 0, _resolved.Count - 1);
            for (int i = 0; i < _resolved.Count; i++)
                if (i != activeIndex) _resolved[i].SetVisible(false);
        }

        private void Resolve()
        {
            _resolved.Clear();
            if (renderers == null) return;
            foreach (var r in renderers)
                if (r is IBoxRenderer box) _resolved.Add(box);
        }
    }
}
