# Selecting Bad

[![Version](https://img.shields.io/github/v/release/gizlikodlar/SelectingBad?style=flat&label=Version&labelColor=41454a&color=28679b)](https://github.com/gizlikodlar/SelectingBad/releases/latest)
[![Total Downloads](https://img.shields.io/github/downloads/gizlikodlar/SelectingBad/SelectingBad.dll?label=Total%20Downloads&displayAssetName=false&color=18743a)](https://github.com/gizlikodlar/SelectingBad/releases)
[![Latest Downloads](https://img.shields.io/github/downloads/gizlikodlar/SelectingBad/latest/SelectingBad.dll?label=Latest%20Downloads&displayAssetName=false&color=28679b)](https://github.com/gizlikodlar/SelectingBad/releases/latest)
[![Stars](https://img.shields.io/github/stars/gizlikodlar/SelectingBad.svg?style=flat&label=Stars&labelColor=41454a&color=925c00)](https://github.com/gizlikodlar/SelectingBad/stargazers)
[![Watchers](https://img.shields.io/github/watchers/gizlikodlar/SelectingBad.svg?style=flat&label=Watchers&labelColor=41454a&color=6741a6)](https://github.com/gizlikodlar/SelectingBad/watchers)

**Bad gear first. Good gear for later.**

Tired of the radial menu automatically selecting your best equipment?

Selecting Bad reverses this behavior. When selecting a bow, torch, or storm lantern through the radial menu (SPACE), the mod automatically prioritizes the lowest-condition usable item, allowing you to use worn equipment first and save your best gear for later.

**More than just condition-based selection — a smarter, more intuitive radial menu.**

Selecting Bad also improves equipment counters, condition and fuel displays, and equipment switching, making the radial menu clearer and easier to use.

Manual inventory selection remains unchanged.

[![Download Latest Release — Stable](https://img.shields.io/badge/Download%20Latest%20Release-Stable-18743a?style=flat&labelColor=41454a)](https://github.com/gizlikodlar/SelectingBad/releases/latest)

## Features

- **Use worn gear first.** Bow, torch, and storm lantern slots automatically select the lowest-condition usable item of the chosen variant. Storm lanterns need fuel to qualify for automatic selection.
- **See what you'll equip.** The radial menu excludes the item you're holding and displays the condition of the actual replacement. Storm lanterns also show that replacement's fuel level. A slot goes inactive when it has no usable replacement.
- **Switch in one click.** Selecting a replacement puts away your current bow, unlit torch, or storm lantern and equips the item shown. When switching from a lit lantern, the game extinguishes it and returns it to inventory. Gear you put away can reappear as a candidate the next time you open the radial menu.
- **Chain torches.** Switch from a burning torch to an unlit replacement in one click. The game drops the burning torch while equipping the replacement. The mod respects torch ignition and extinguishing transitions.
- **Choose your preferences.** Bow, Torch, Arrow, and Storm Lantern settings are independent, apply on confirmation, and persist across restarts. The Mod Settings integration is optional.
- **Keep your regular controls.** Manual inventory selection and the game's standard controls for putting away and dropping equipment still work as usual.

**Know exactly what's left in your inventory.**

If you have five usable torches and are holding one, the radial menu displays four available replacements instead of five. The currently equipped item is excluded, so the counter reflects what you can actually switch to.

This makes it easier to understand how many usable replacements remain in your inventory without having to open it.

The same principle applies to bows and storm lanterns. Empty storm lanterns are also excluded from the available replacement count.

For bows, the held item is excluded from the slot's candidates. Numeric replacement counts are shown for torches and storm lanterns.

## Settings

With Mod Settings installed, go to **Options → Mod Settings → Selecting Bad → Open Editor**. All four switches default to **ON**. Select **Confirm** to save and apply changes. **Cancel** discards the draft, and **Reset to Defaults** sets all four switches to ON for your next confirmation.

| Setting | ON | OFF |
| --- | --- | --- |
| **Bow** | Selects the lowest-condition usable bow of the chosen variant and enables the improved bow radial behavior. | Restores the game's original bow radial selection and interactions. |
| **Torch** | Selects the lowest-condition usable torch of the chosen variant and enables the improved torch radial behavior, including counters and burning-torch switches. | Restores the game's original torch radial selection, displays, and interactions. |
| **Arrow** | Uses the game's built-in lowest-condition selection for the chosen arrow type. | Prefers the highest-condition usable arrow of the chosen type when nocking an arrow. |
| **Storm Lantern** | Selects the lowest-condition usable lantern with fuel and enables the improved lantern radial behavior. | Restores the game's original lantern radial selection, displays, and interactions. |

Without Mod Settings, the mod runs with all four defaults. The bow, torch, and storm lantern radial improvements stay enabled, and arrow selection uses the game's lowest-condition behavior.

## Installation and compatibility

1. Install [MelonLoader](https://github.com/LavaGang/MelonLoader/releases/tag/v0.7.2) for The Long Dark.
2. Download `SelectingBad.dll` from [GitHub Releases](https://github.com/gizlikodlar/SelectingBad/releases).
3. Copy `SelectingBad.dll` into the `Mods` folder inside your The Long Dark installation.
4. Optionally, install [Mod Settings](https://github.com/DigitalzombieTLD/ModSettings) to configure the mod. Launch the game.

Tested on **The Long Dark 2.61 (Steam)** with **MelonLoader 0.7.2**. The editor was tested with **Mod Settings 2.2.6**.

## Screenshots

### Open Editor in Mod Settings

![Selecting Bad selected in Mod Settings with the Open Editor button visible](docs/images/open-editor.jpg)

### Selecting Bad settings editor

![The Selecting Bad editor with independent switches for Bow, Torch, Arrow, and Storm Lantern](docs/images/settings-editor.png)

## Cover art

<p align="center">
  <img src="docs/images/cover.png" alt="Selecting Bad cover art, with a winter forest and an equipment radial menu" width="50%">
</p>

## Building from source

The build uses the .NET 6 runtime, a Roslyn C# compiler, and the interop assemblies MelonLoader generates after the game has launched at least once. It also uses `ModSettings.dll` as a compile-time reference.

```powershell
.\Build.ps1 -GameDir '<The Long Dark installation folder>'
```

Pass `-Compiler` to point to a specific Roslyn `csc.dll`, `-RuntimeDir` to select a .NET 6 runtime directory, or `-ModSettingsPath` if the Mod Settings reference is outside the game's `Mods` folder. The build writes `dist/SelectingBad.dll`.

## License

Selecting Bad is free for personal use under the [project license](LICENSE).

If Selecting Bad makes your radial menu easier to use, consider giving the repo a ⭐. Bug reports and suggestions are welcome through [GitHub Issues](https://github.com/gizlikodlar/SelectingBad/issues).
