# Thrall Assembling for Meitou

A port of the Kenshi mod **Thrall Assembling** to [MeitouClient](https://github.com/VlcekM/MeitouClient).
Also on the Steam Workshop: [[Meitou Client] Thrall Assembling Port](https://steamcommunity.com/sharedfiles/filedetails/?id=3866977530).

## What it does

It adds a **Thrall kit** recipe to the Robotics Bench. When a kit is finished, it is used up and an **Assembled Thrall** appears next to the
bench and joins the squad of the character who built it. A kit costs 8 robotic components and 4 repair kits.

If a kit ends up in a character's inventory, select that character and it will assemble next to them.

## Requirements

- MeitouClient 0.59.2 or newer
- RE_Kenshi and the original mod are not needed. This port does not work in the original Kenshi or with RE_Kenshi.

## Install

1. Copy the `ThrallAssembleMeitou` folder from this repo into Kenshi's `mods` folder, so that you get
   `Kenshi\mods\ThrallAssembleMeitou\meitou.json`.
2. Turn on **ThrallAssembleMeitou** in the Meitou launcher.

Use this copy or the Workshop one, not both.

## What changed in the port

- The original's C++ plugin for RE_Kenshi was rewritten in C# for Meitou.
- If the usual spot is blocked, the thrall appears at the nearest free spot tried. If there is none, the kit is kept and tried again.
- Kits that a town's own bench makes are left alone.

As in the original, thralls ignore the squad and faction size limits. Save before you remove the mod: thralls and kits in a save depend on it.

## Build it yourself

With the .NET 11 SDK and MeitouClient 0.59.2 installed:

```powershell
dotnet build source -c Release
```

For another Meitou version, add `-p:MeitouDir=<folder with MeitouClient.dll>`. Then copy
`source\bin\Release\net11.0\ThrallAssemble.Meitou.dll` into the `ThrallAssembleMeitou` folder.

The DLL in this repo is built from this source without a debug path, so it is not byte-identical to the Workshop one.

## Credits

- Original mod: [Thrall Assembling](https://steamcommunity.com/sharedfiles/filedetails/?id=3777206966) by **luckyren** (Rokeshi). The idea, the
  kit and its icon are theirs. The port is shared with their permission.

## License

The port's own code (`source` and `ThrallAssemble.Meitou.dll`) is under the GNU General Public License, version 3 or, at your option, any
later version. The text is in [LICENSE](LICENSE).

It does not cover luckyren's work: the kit's icon and the original mod data that `ThrallAssembleMeitou.mod` is based on. For those, ask luckyren.
