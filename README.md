# Selecting Bad

[![Version](https://img.shields.io/github/v/release/gizlikodlar/SelectingBad?style=flat&label=Version&labelColor=41454a&color=28679b)](https://github.com/gizlikodlar/SelectingBad/releases/latest)
[![Total Downloads](https://img.shields.io/github/downloads/gizlikodlar/SelectingBad/SelectingBad.dll?label=Total%20Downloads&displayAssetName=false&color=18743a)](https://github.com/gizlikodlar/SelectingBad/releases)
[![Latest Downloads](https://img.shields.io/github/downloads/gizlikodlar/SelectingBad/latest/SelectingBad.dll?label=Latest%20Downloads&displayAssetName=false&color=28679b)](https://github.com/gizlikodlar/SelectingBad/releases/latest)
[![Stars](https://img.shields.io/github/stars/gizlikodlar/SelectingBad.svg?style=flat&label=Stars&labelColor=41454a&color=925c00)](https://github.com/gizlikodlar/SelectingBad/stargazers)
[![Watchers](https://img.shields.io/github/watchers/gizlikodlar/SelectingBad.svg?style=flat&label=Watchers&labelColor=41454a&color=6741a6)](https://github.com/gizlikodlar/SelectingBad/watchers)

[![Download Latest Release — Stable](https://img.shields.io/badge/Download%20Latest%20Release-Stable-18743a?style=flat&labelColor=41454a)](https://github.com/gizlikodlar/SelectingBad/releases/latest)

Tired of the radial menu automatically selecting your best equipment?

When you select a bow, torch, storm lantern, or firearm through the radial menu (SPACE), Selecting Bad prioritizes the lowest-condition usable item of that model. You can use worn equipment first and save your best gear for later.

**More than just condition-based selection — a smarter, more intuitive radial menu.**

Selecting Bad also improves equipment counters, condition and fuel displays, and equipment switching, making the radial menu clearer and easier to use.

The number beside an icon is the **total usable quantity of that variant**, including the one in your hand. The same rule applies to bows, torches, storm lanterns, flashlights, matches, stones, handheld flares, noise makers, hunting rifles, revolvers, shotguns, and distress pistols. Ruined gear and empty lanterns don't count. Lit torches and flares in your hand still count.

| Usable items | What you see |
| --- | --- |
| Two or more | The total count beside the icon for that model. |
| One, in your pack | A selectable icon without a number. |
| One, in your hand | A dimmed icon without a number. Clicking it leaves the item in your hand. |
| None in your pack or hand | An empty slot. |

For example, when you hold one torch and carry one usable spare, the icon shows **2**. Selecting it equips the spare. When only the torch in your hand remains, the number disappears and the icon dims.

The radial menu keeps the icons visible while you light or extinguish a lantern or torch. Switching between items of that kind stays locked until the action finishes. If you're lighting a torch with a match, wait for it to catch before opening the wheel. Opening it early can interrupt ignition and cost you the match.

Red and marine flares have separate counts. A spent, wet, or thrown flare cannot be selected as a replacement. Stone stacks count by the number of units.

Wooden and cardboard matches have separate counts. A burning match and two unused matches of that type show **3**. When you hold the last match of a type, its icon dims and the other type remains available.

Standard and long-lasting flashlights have separate counts. The wheel checks stored battery charge, so a charged flashlight still counts outside an aurora. A drained spare does not count.

The light source wheel has eight slots for nine possible item types. Selecting Bad keeps the game's slot order. If you carry all nine, the long-lasting flashlight has no free slot.

Noise makers keep the game's selection order. If you open the weapon wheel with a lit fuse, the noise maker slot stays dimmed and cannot be clicked, even with spares. The count includes the one in your hand. For example, one lit noise maker and two usable spares show a dimmed **3**. After it goes off, close and reopen the wheel to see the two remaining noise makers in an active slot. A single noise maker has no number.

Hunting rifles, revolvers, and distress pistols prioritize the lowest-condition usable gun of the selected model. Ammunition does not affect priority or the number of usable guns. For example, an unloaded 25% revolver takes priority over a loaded 90% revolver of the same model. The same rule covers shotguns in code. The shotgun was unavailable in our test installation, so only simulated tests cover it.

Revolvers, distress pistols, and handheld flares keep the game's two-step interaction. When you have a spare, select the slot once to put away the current item, then select it again to equip an item. The wheel checks the available guns again, so it can select the one you just put away if it has the lowest condition. A lit flare drops to the ground when you put it away.

Bear spears keep their original radial behavior.

## Dedication & Inspiration

Selecting Bad is dedicated to **Zaknafein**, whose survival strategies in The Long Dark inspired the creation of this mod.

His strategy of using the lowest-condition torches first to reduce carried weight more quickly was the original inspiration.

Constantly searching for and manually selecting the lowest-condition torch while torch chaining can become tedious. Similarly, automatically selecting the best-condition bow when you would rather wear out an older one is not always desirable.

Selecting Bad was created to eliminate these unnecessary inconveniences, making resource and weight management more intuitive without compromising the original survival experience.

Thank you, Zaknafein, for the inspiration!

## Settings

With Mod Settings installed, go to **Options → Mod Settings → Selecting Bad → Open Editor**. All switches default to **ON**. Select **Confirm** to save and apply changes. **Cancel** discards the draft, and **Reset to Defaults** sets all switches to ON for your next confirmation.

| Setting | ON | OFF |
| --- | --- | --- |
| **Bow** | Selects the lowest-condition usable bow of the chosen variant and enables the improved bow radial behavior. | Restores the game's original bow radial selection and interactions. |
| **Torch** | Selects the lowest-condition usable torch of the chosen variant and enables the improved torch radial behavior, including counters and burning-torch switches. | Restores the game's original torch radial selection, displays, and interactions. |
| **Arrow** | Uses the game's built-in lowest-condition selection for the chosen arrow type. | Prefers the highest-condition usable arrow of the chosen type when nocking an arrow. |
| **Storm Lantern** | Selects the lowest-condition usable lantern with fuel and enables the improved lantern radial behavior. | Restores the game's original lantern radial selection, displays, and interactions. |
| **Firearms** | Counts usable guns by model, dims the last one in hand, and prioritizes the lowest-condition usable gun of that model. | Restores the original firearm slots and selection. |

Stones, handheld flares, noise makers, flashlights, and matches use the improved radial display automatically and keep the game's selection order.

Without Mod Settings, all features use their defaults.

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

![The Selecting Bad editor with five condition settings for bows, torches, arrows, storm lanterns, and firearms](docs/images/settings-editor.png)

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

Run `.\tests\Test.ps1 -Compiler '<path to csc.dll>'` to check the selection and counting rules with simulated gear. The test doubles are excluded from the mod build.

## License

Selecting Bad is free for personal use under the [project license](LICENSE).

If Selecting Bad makes your radial menu easier to use, consider giving the repo a ⭐. Bug reports and suggestions are welcome through [GitHub Issues](https://github.com/gizlikodlar/SelectingBad/issues).
