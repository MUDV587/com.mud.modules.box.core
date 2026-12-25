# MUD.Modules.Box.Core

Shared contracts, math, and shader helpers for 2D/UI rect rendering with swappable backends. Every `com.mud.modules.box.renderer.*` package implements `IBoxRenderer` against this contract, so a selection box or bounds editor looks and behaves the same whichever backend draws it.

![The same demo rendered by eight backends](Documentation~/screenshot.png)

*The same `BoxSnapshot` rendered by the eight bundled backends: ALINE, LineRenderer, RendererFeature, Shader, Shapes, SpriteRenderer, UGUI and UIToolkit.*

## Features

- **Snapshot data** - `BoxSnapshot` (rect + style + layering), `BoxRectData` (state, space, rect, pointer id), `BoxStyle` (fill/stroke colors, width, offset, line mode, dash settings, corner radius, opacity), `BoxLayering` / `RenderLayerRef`.
- **Enums and flags** - `BoxSpace` (`Screen`, `WorldXZ`), `BoxState`, `BoxLineMode` (`Solid`, `Dashed`, `Dotted`), `StrokeSpace`, `DashShape`, `DashTimeSource`, and `BoxFeature` capability flags.
- **Renderer interfaces** - `IBoxRenderer` plus optional capability interfaces: `IWorldRectCapable`, `IScreenOverlayCapable`, `ISpriteLayeredCapable`, `INineSliceCapable`, `IStyleCapable`, `IDashAnimatedCapable`.
- **Shared math** - `BoxRenderMath`: opacity, corner radius clamping, screen-to-world XZ projection, pixels-per-unit, rect perimeter and rounded-rect perimeter sampling, stroke/dash unit conversion, and the shared dash animation clock (`AdvanceDash`).
- **Material helpers** - `BoxMaterial.Resolve` / `Apply` map a `BoxStyle` onto the shared `MUD/SelectionBox/Rect` shader properties (colors, stroke, corner radius, dash parameters, offset, mode).
- **Screen quad helper** - `BoxQuad.FromScreenRect` projects a screen rect onto a camera-facing plane for perspective, orthographic and rotated cameras.
- **Backend group** - `BoxBackendGroup` holds several renderer backends and activates exactly one at a time.
- **Shared shader include** - `Runtime/Shaders/SelectionBoxOutline.cginc` provides the SDF outline/dash alpha used by the Shader, RendererFeature, SpriteRenderer and UGUI backends.

## Requirements

- Unity **2022.3 LTS** or newer.
- No package dependencies. Individual renderer backends declare their own dependencies (ALINE, Shapes, URP, UGUI, UI Toolkit).

## Installation

### Package Manager (Git URL)

1. Open **Window > Package Manager**.
2. Click **+**.
3. Choose **Add package from git URL...**.
4. Enter:

```text
https://github.com/MUDV587/com.mud.modules.box.core.git#v0.2.0
```

### manifest.json

Add this entry to `Packages/manifest.json`:

```json
"com.mud.modules.box.core": "https://github.com/MUDV587/com.mud.modules.box.core.git#v0.2.0"
```

## Quick Start

Apply a snapshot directly to any renderer backend (for example a component from one of the `com.mud.modules.box.renderer.*` packages):

```csharp
using MUD.Modules.Box;
using UnityEngine;

public sealed class BoxExample : MonoBehaviour
{
    [SerializeField] private MonoBehaviour rendererBehaviour; // any IBoxRenderer backend component

    private void Start()
    {
        var renderer = (IBoxRenderer)rendererBehaviour;

        var style = BoxStyle.DefaultScreen;
        style.FillColor = new Color(0.2f, 0.7f, 1f, 0.12f);
        style.StrokeColor = new Color(0.2f, 0.7f, 1f, 1f);
        style.LineMode = BoxLineMode.Dashed;
        style.CornerRadius = 8f;

        renderer.Apply(new BoxSnapshot
        {
            Rect = new BoxRectData
            {
                State = BoxState.Confirmed,
                Space = BoxSpace.Screen,
                Rect = new Rect(300f, 300f, 400f, 300f),
                PointerId = -1,
            },
            Style = style,
            Layering = BoxLayering.SplitByOrder(0, -1, 1),
        });
    }
}
```

For drag-to-select or bounds editing, use [`com.mud.modules.selectionbox.core`](https://github.com/MUDV587/com.mud.modules.selectionbox.core) or [`com.mud.modules.boundsbox.core`](https://github.com/MUDV587/com.mud.modules.boundsbox.core) with a renderer backend.

## Package layout

| Path | Contents |
|---|---|
| `Runtime/Data/` | `BoxSnapshot`, `BoxRectData`, `BoxStyle`, `RenderLayerRef`, enums (`BoxEnums.cs`) |
| `Runtime/Render/` | `IBoxRenderer`, capability interfaces, `BoxRenderMath`, `BoxMaterial`, `BoxQuad` |
| `Runtime/BoxBackendGroup.cs` | Enables one renderer backend out of a group |
| `Runtime/Shaders/SelectionBoxOutline.cginc` | Shared outline/dash SDF functions for shader-based backends |
| `Tests/` | EditMode tests for math, material resolution and `BoxBackendGroup` |

## Renderer contract

Every `IBoxRenderer` backend must follow these rules so swapping backends does not change behavior.

### State and visibility

- `Apply(in BoxSnapshot)` is authoritative: it replaces the stored snapshot and sets visibility from `snapshot.IsVisible`.
- `SetVisible(false)` hides immediately; `SetVisible(true)` cannot show a snapshot whose `IsVisible` is false. The next `Apply` resets the gate.
- `IsVisible` must report `_visible && _snapshot.IsVisible`.
- `IsSupported` reports whether the backend can render in the current environment (required component/material/camera references present).
- `SetStyle`, `SetLayering`, `SetDashAnimation` update the stored state for the next frame/apply; they must not resurrect a hidden box.

### Spaces and geometry

- `BoxSpace.Screen`: `Rect` is in screen pixels, origin bottom-left. It must match that rect exactly on screen regardless of camera projection or rotation (overlay semantics), and must not depend on a world plane.
- `BoxSpace.WorldXZ`: `Rect.x` → world X, `Rect.y` → world Z, placed at `worldY` plus layering Z offset. Drawn flat facing +Y.
- `CornerRadius` is clamped to `[0, min(width, height) / 2]` using `BoxRenderMath.ResolveCornerRadius` (rect units).

### Style, units, and math

- Opacity: both fill and stroke colors use `BoxRenderMath.WithOpacity(color, ResolveOpacity(style))`; alpha ≤ 0.001 is treated as invisible.
- Shared conversions live in `BoxRenderMath`; do not re-derive them per backend:
  - `LengthToPixels(value, space, ppu)` / `LengthFromPixels(value, space, ppu)` for stroke width, dash/gap, and dash offset.
  - `AdvanceDash(ref animOffset, style)` for the shared dash animation clock/direction.
- `StrokeSpace.ScreenPixels` values are screen pixels; `WorldUnits` values are world/rect units.
- Dash animation phase (`animOffset`) is separate from `style.DashOffset`. Never seed the animation accumulator with `DashOffset`; add `DashOffset` once at draw time. `AdvanceDash` derives the phase from a shared clock, so all boxes animate in sync.
- Positive `DashOffset` walks the pattern from the bottom-left along the bottom edge, i.e. counter-clockwise as seen on screen. Backends working in a y-down space (UI Toolkit) negate it so the on-screen direction matches.

### Fill, stroke, dashes, dots

- Fill covers the full rect.
- Stroke is inside the rect: the outline path is inset by half the stroke width so the stroke's outer edge touches the rect bounds. Fill sits under the stroke.
- `Solid`: continuous perimeter outline.
- `Dashed` / `Custom`: dash/gap lengths × `DashScale`, continuous around the perimeter in bottom-left → bottom-right → top-right → top-left order, wrapping across corners. Positive `DashOffset` advances along that order.
- `Dotted`: dot diameter = stroke width, gap = 1.5 × stroke width (period = 2.5 × stroke width, scaled by `DashScale`), placed along the same perimeter order. Backends that cannot drop sub-pixel segments should draw primitive dots rather than tiny dashes.

### Layering

- `BoxLayering.Fill` / `Outline` hold `RenderLayerRef(SortingLayerId, SortingOrder, ZOffset)`.
- 2D/UI backends map `SortingLayerId`/`SortingOrder` to their sorting system; world-space backends honor `ZOffset` along the view/depth axis. Fill is drawn behind outline.
- A backend that cannot honor one of those axes documents it in its README (e.g. ALINE `Screen` ignores ZOffset).

### Capability flags

- Each flag claimed in `Supports(...)` must match actual behavior, not just intent:
  - `Fill`, `Stroke`: basic rendering.
  - `CornerRadius`, `DashedStroke` (includes Dotted), `AnimatedDash`, `DashShape` (rounded dashes), `StrokeOffset`: optional style features.
  - `ScreenPixelStroke`, `WorldUnitStroke`: `StrokeWidth` works in that `StrokeSpace`.
  - `Layering`: see above.
- Do not claim a feature while a known bug makes it non-functional; drop the flag or fix it first.
- Capability tests must assert the exact matrix plus behavior/state checks, not copy the same constant from the runtime.

## Backends

| Package | Description |
|---|---|
| [`com.mud.modules.box.renderer.aline`](https://github.com/MUDV587/com.mud.modules.box.renderer.aline) | ALINE immediate-mode drawing |
| [`com.mud.modules.box.renderer.linerenderer`](https://github.com/MUDV587/com.mud.modules.box.renderer.linerenderer) | `LineRenderer` stroke + companion fill quad |
| [`com.mud.modules.box.renderer.rendererfeature`](https://github.com/MUDV587/com.mud.modules.box.renderer.rendererfeature) | URP `ScriptableRendererFeature` single-pass quad |
| [`com.mud.modules.box.renderer.shader`](https://github.com/MUDV587/com.mud.modules.box.renderer.shader) | Single-pass quad + shader material |
| [`com.mud.modules.box.renderer.shapes`](https://github.com/MUDV587/com.mud.modules.box.renderer.shapes) | Shapes immediate-mode drawing |
| [`com.mud.modules.box.renderer.spriterenderer`](https://github.com/MUDV587/com.mud.modules.box.renderer.spriterenderer) | Fill sprite + ring outline sprite |
| [`com.mud.modules.box.renderer.ugui`](https://github.com/MUDV587/com.mud.modules.box.renderer.ugui) | UGUI `Image` fill + procedural outline |
| [`com.mud.modules.box.renderer.uitoolkit`](https://github.com/MUDV587/com.mud.modules.box.renderer.uitoolkit) | UI Toolkit `VisualElement` + `Painter2D` |

Each renderer README includes its feature/limitation table, units and space notes, layering mapping, sample description and known limits.

## License

MIT. See [LICENSE](./LICENSE).
