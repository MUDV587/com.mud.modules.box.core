using System;

namespace MUD.Modules.Box
{
    /// <summary>Renderer backend. Apply receives an immutable snapshot; implement optional capability interfaces for extra features.</summary>
    public interface IBoxRenderer : IDisposable
    {
        /// <summary>True if this backend can render in the current environment.</summary>
        bool IsSupported { get; }
        bool IsVisible { get; }

        void SetVisible(bool visible);
        void Apply(in BoxSnapshot snapshot);

        /// <summary>Query whether an optional feature is supported by this backend.</summary>
        bool Supports(BoxFeature feature);
    }
}
