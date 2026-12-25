# Changelog

All notable changes to this package will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [0.2.0] - 2026-12-25

### Added

- `BoxBackendGroup` component to hold several renderer backends and activate exactly one at a time (deduplicates entries, skips destroyed backends, hides all backends when disabled).
- EditMode tests for `BoxBackendGroup` and additional `BoxRenderMath` edge cases.

### Fixed

- `BoxMaterial.Resolve` now treats a disabled, fully transparent or zero-width stroke as invisible, so the fill is no longer inset by a stroke that is not drawn (matches the CPU backends).
- `SelectionBoxOutline.cginc` keeps the SDF in the rect's own aspect ratio instead of expanding it to the stroke width, so rounded corners are no longer distorted when the stroke is wider than the rect.
- `SelectionBoxOutline.cginc` treats legacy `BoxLineMode.Custom` as dashed (only `Dotted` uses the dotted branch).
- `BoxRenderMath.TryScreenToWorldXZ` returns `false` when the screen ray misses the XZ plane instead of projecting a fallback point.

## [0.1.0] - 2026-12-23

### Added

- Initial package: `BoxSnapshot`, `BoxRectData`, `BoxStyle`, `BoxLayering`, `IBoxRenderer` and capability interfaces, `BoxRenderMath`, `BoxMaterial`, `BoxQuad` and the shared `SelectionBoxOutline.cginc` shader include.
