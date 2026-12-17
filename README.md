# HHG - Common
Shared runtime and editor code for the HHG packages: actions, requirements, data structures, extensions, scriptable assets, saving, scene and asset registries, time effects, and editor tools.

## Install
In the Package Manager, click **+ > Install package from git URL** and enter:

```
https://github.com/HalfHumanGames/HHG.Common.git
```

## Assemblies
| Assembly | Loaded when |
| --- | --- |
| `HHG.Common.Runtime` / `HHG.Common.Editor` | Always |
| `HHG.Common.InputSystem` | `com.unity.inputsystem` is installed |
| `HHG.Common.Tilemap` (+ `.Editor`) | the Tilemap module is enabled (editor brushes also need `com.unity.2d.tilemap`; rule tile menu items need `com.unity.2d.tilemap.extras`) |
| `HHG.Common.Splines` | `com.unity.splines` is installed |
| `HHG.Common.Timeline` | `com.unity.timeline` is installed |
| `HHG.Common.Animation2D` (+ `.Editor`) | `com.unity.2d.animation` is installed (editor menus also need `com.unity.2d.psdimporter`) |
| `HHG.Common.Navigation` | the AI module is enabled |

Addressables support in the core assembly (`Database`, `AddressablesUtil`, `AddressableExtensions`) compiles only when `com.unity.addressables` is installed. Cheats need `com.unity.inputsystem`.

## Samples
One sample, **Samples**: a cheat manager, difficulty, options and save file assets.
