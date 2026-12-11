![Selecting Bad cover art, with a winter forest and an equipment radial menu](docs/images/cover.png)

# Selecting Bad

*Bad gear first. Good gear for later.*

**More than just condition-based selection — a smarter, more intuitive radial menu.**

Selecting Bad is a quality-of-life mod for The Long Dark by **gizlikodlar**. It brings the weakest usable gear to the front of the radial menu and makes it clear what you'll equip before you click.

**Stable version:** v1.0.0

## Features

- **Use worn gear first.** Bow and torch slots automatically select the lowest-condition usable item of the chosen variant.
- **See what's available.** The bow and torch radial slots exclude the item you're holding. The condition readout describes the item you'll equip, and the torch counter counts usable alternatives for that slot. A slot goes inactive when it has no usable replacement.
- **Switch in one click.** Selecting a replacement puts away your current bow or unlit torch and equips the item shown. Gear you put away can reappear as a candidate the next time you open the radial menu.
- **Chain torches.** Switch from a burning torch to an unlit replacement in one click. The game drops the burning torch while equipping the replacement. The mod respects torch ignition and extinguishing transitions.
- **Choose your preferences.** Bow, Torch, and Arrow settings are independent, apply on confirmation, and persist across restarts. The Mod Settings integration is optional.
- **Keep your regular controls.** Manual inventory selection and the game's standard controls for putting away and dropping equipment still work as usual.

## Settings

With Mod Settings installed, go to **Options → Mod Settings → Selecting Bad → Open Editor**. All three switches default to **ON**. Select **Confirm** to save and apply changes. **Cancel** discards the draft, and **Reset to Defaults** sets all three switches to ON for your next confirmation.

| Setting | ON | OFF |
| --- | --- | --- |
| **Bow** | Selects the lowest-condition usable bow of the chosen variant and enables the improved bow radial behavior. | Restores the game's original bow radial selection and interactions. |
| **Torch** | Selects the lowest-condition usable torch of the chosen variant and enables the improved torch radial behavior, including counters and burning-torch switches. | Restores the game's original torch radial selection, displays, and interactions. |
| **Arrow** | Uses the game's built-in lowest-condition selection for the chosen arrow type. | Prefers the highest-condition usable arrow of the chosen type when nocking an arrow. |

Without Mod Settings, the mod runs with all three defaults. The bow and torch radial improvements stay enabled, and arrow selection uses the game's lowest-condition behavior.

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

![The Selecting Bad editor with independent switches for Bow, Torch, and Arrow](docs/images/settings-editor.jpg)

## Building from source

The build uses the .NET 6 runtime, a Roslyn C# compiler, and the interop assemblies MelonLoader generates after the game has launched at least once. It also uses `ModSettings.dll` as a compile-time reference.

```powershell
.\Build.ps1 -GameDir '<The Long Dark installation folder>'
```

Pass `-Compiler` to point to a specific Roslyn `csc.dll`, `-RuntimeDir` to select a .NET 6 runtime directory, or `-ModSettingsPath` if the Mod Settings reference is outside the game's `Mods` folder. The build writes `dist/SelectingBad.dll`.

## License

Selecting Bad is free for personal use under the [project license](LICENSE).

If Selecting Bad makes your radial menu easier to use, consider giving the repo a ⭐. Bug reports and suggestions are welcome through [GitHub Issues](https://github.com/gizlikodlar/SelectingBad/issues).
