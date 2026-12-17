# Changelog

## [Unreleased]
### Changed (package cleanup)
- UI widgets (layout, tooltips, rebinding, navigation, selectable state, gradient map, data binding, `UIButton`, `UIBuildVersion`, `UIDraggable`) moved to HHG.UI, namespace `HHG.UI.Runtime`.
- `Delaunator` and `PoissonDiskSampling` moved to HHG.NodeMap, namespace `HHG.NodeMap.Runtime`.
- Optional integrations split into their own assemblies that only compile when their package or module is present (Input System, Tilemap, Splines, Timeline, 2D Animation, Navigation).
- Dropped the Mathematics, Addressables, Splines, Input System, Timeline, TextMeshPro and MackySoft SerializeReference Extensions dependencies; minimum Unity is 6000.0.
- `[SubclassSelector]` replaced with Toolbox's `[ReferencePicker]`.
- Renamed `SelectableNaviation` to `SelectableNavigation` and `ILayerdTile` to `ILayeredTile`.
- `TreeVisitor`, `Rotate`, `SpriteNormalMapper` and `IFriend` moved to `HHG.Common.Runtime`.
- Removed `using System;` across the package; root `System` types are written fully qualified.
- Samples moved to `Samples~` (import from the Package Manager).
- Re-enabled `ActionDoParallelAsync` (runs async actions in parallel).
- Removed the old commented-out `Session` save system (`Session`, `ISessionState`, `ActionSession*`, `SmartIO`).
### Fixed
- `SceneObjectRegistry` failed to compile in player builds.


### Added
- `UIGradientMap` shader and component: recolors grayscale UI sprites through a ramp from a `GradientMapPalette`, with fades between rows and ramp alpha support.
- `GradientMapPalette` asset: gradient ramps (`GradientMapRamp` sub-assets, referenced directly) baked into one shared material, so recolored graphics still batch.
- `StateButton`: a `Button` that raises `StateChanged` and has an `IsAvailable` flag for buttons that stay selectable but look unusable.
- `SelectableStateHandler<T>` with `GradientMapStateHandler` and `GraphicColorStateHandler`: per-state values (plus unavailable overrides and a code-driven override) with fades.
- `LayoutBackground`: sizes a child to cover its laid-out siblings plus padding, and to zero when there are none; works under any layout group.

### Changed
- `SubAssetList<T>` now only stores its items. The names list and `SyncSubAssetList` are gone; use the Sub-Asset tools instead.

### Added (editor)
- Sub-Asset tools for any `SubAssetList` field: an inspector line with the count and an Add button, and Project window right-click `Tools > Sub-Assets >` Add, Rename, Duplicate, Delete, Move Up/Down and Repair List.
