# Appraisal Guide Opener

A **Probably Stolen** mod that opens the matching appraisal guide when you use
the magnifying glass on an item you are inspecting.

## Features

- Uses the magnifying glass on an item as usual.
- If you own the related guide document, it opens automatically on top of the
  inspection screen.
- Only opens guides you actually own. If you do not have the guide, nothing
  changes.
- Works with guides kept in your inventory, document folder, showcase, or
  anywhere else the game lists them as owned.
- Closes the guide automatically when the inspection ends, when you confront
  the buyer, or when the confront panel closes.

Supported guide types:

| Inspected item | Guide document |
| --- | --- |
| Hand | Hand guide |
| Ribwich | Ribwich guide |
| Plasma cartridge / plasma fuel | Fuel guide |
| Injector (including Immunivax) | Injector guide |
| Cigarettes | Cigarette guide |
| Food stamps | Stamp guide |

Appraisal types added by other mods are also supported when they register a
`guideItemId` with the game's appraisal registry.

## Install (players)

No build tools are needed.

1. Go to the [latest release](../../releases/latest).
2. Download `AppraisalGuideOpener-v<version>.zip`.
3. Extract the `AppraisalGuideOpener` folder from the zip into:

   ```text
   <Steam library>\steamapps\common\Probably Stolen\Mods\
   ```

   The result should look like:

   ```text
   Probably Stolen\Mods\AppraisalGuideOpener\manifest.xml
   Probably Stolen\Mods\AppraisalGuideOpener\AppraisalGuideOpener.dll
   ```

4. Start the game, open **Mods**, trust/enable **Appraisal Guide Opener**, and
   restart.

The mod targets **Probably Stolen 1.0.1.5**.

## Usage

Select the magnifying glass, then use it on an inspectable customer item as
usual. If the matching guide is in your store, the guide opens automatically.

Close the guide to return to the inspection screen. It also closes on its own
when you finish the inspection, confront the buyer, or close the confront
panel.

## Settings

The game's **Mods** screen shows:

- **Open appraisal guides** — turn the automatic guide opening on or off.

## Troubleshooting

If a guide does not open, make sure you own that guide and the item is one of
the supported types above. With the game's developer mode enabled, the mod logs
missing or unreadable guides in `Player.log`.

## Build from source

Requirements:

- Probably Stolen installed locally.
- .NET 8 SDK.

From this folder:

```powershell
.\build.ps1 -GameDir "E:\SteamLibrary\steamapps\common\Probably Stolen"
```

This produces:

```text
dist\AppraisalGuideOpener\                  unpacked mod folder
dist\AppraisalGuideOpener-v1.1.0.zip       release archive
```

To build, package and install directly into the local game:

```powershell
.\build.ps1 -GameDir "E:\SteamLibrary\steamapps\common\Probably Stolen" -Install
```

Then enable/trust the mod in the game's **Mods** screen and restart. Pass
`-GameDir` if the game is installed elsewhere.

The build uses the game's own `Assembly-CSharp.dll`, so it cannot be compiled
on a machine without the game installed.

## License

[MIT](LICENSE)
