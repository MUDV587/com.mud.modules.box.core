# MUD.Modules.SelectionBox.Core

Shared data, input controllers, and renderer contracts for SelectionBox backend packages.

## Renderer contract

Every `ISelectionBoxRenderer` backend must follow these rules so swapping backends does not change behavior.

### State and visibility

- `Apply(in SelectionBoxSnapshot)` is authoritative: it replaces the stored snapshot and sets visibility from `snapshot.IsVisible`.
- `SetVisible(false)` hides immediately; `SetVisible(true)` cannot show a snapshot whose `IsVisible` is false. The next `Apply` resets the gate.
- `IsVisible` must report `_visible && _snapshot.IsVisible`.
- `IsSupported` reports whether the backend can render in the current environment (required component/material/camera references present).
- `SetStyle`, `SetLayering`, `SetDashAnimation` update the stored state for the next frame/apply; they must not resurrect a hidden box.

### Spaces and geometry

- `SelectionBoxSpace.Screen`: `Rect` is in screen pixels, origin bottom-left. It must match that rect exactly on screen regardless of camera projection or rotation (overlay semantics), and must not depend on a world plane.
- `SelectionBoxSpace.WorldXZ`: `Rect.x` → world X, `Rect.y` → world Z, placed at `worldY` plus layering Z offset. Drawn flat facing +Y.
- `CornerRadius` is clamped to `[0, min(width, height) / 2]` using `SelectionBoxRenderMath.ResolveCornerRadius` (rect units).

### Style, units, and math

- Opacity: both fill and stroke colors use `SelectionBoxRenderMath.WithOpacity(color, ResolveOpacity(style))`; alpha ≤ 0.001 is treated as invisible.
- Shared conversions live in `SelectionBoxRenderMath`; do not re-derive them per backend:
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

- `SelectionBoxLayering.Fill` / `Outline` hold `RenderLayerRef(SortingLayerId, SortingOrder, ZOffset)`.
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

## Package README template

Each `com.mud.modules.selectionbox.renderer.*` README should include:

1. Feature/limitation table matching `Supports(...)`.
2. Units and space notes (Screen implementation, WorldXZ placement, stroke placement).
3. Dash/Dotted behavior.
4. Layering mapping.
5. Known limitations and recommended alternative backend.
6. Sample description and what the sample does not cover (e.g. orthographic-only camera).
