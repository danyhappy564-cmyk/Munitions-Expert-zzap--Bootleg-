<p align="center">
  <a href="README.md"><img alt="한국어" src="https://img.shields.io/badge/%ED%95%9C%EA%B5%AD%EC%96%B4-%ED%95%9C%EA%B5%AD%EC%96%B4%EB%A1%9C%20%EB%B3%B4%EA%B8%B0-6e7681?style=for-the-badge"></a>
  <a href="README.en.md"><img alt="English (this page)" src="https://img.shields.io/badge/English-This%20page-1f6feb?style=for-the-badge"></a>
</p>

### ⚠️ IMPORTANT NOTICE / DISCLAIMER

- **Original Author:** IcyClawz
- **Original Repository:** ClientMods
- **Original Link:** https://github.com/IcyClawz/ClientMods
- **License:** See upstream repository
- **This Port By:** R_F (danyhappy564-cmyk) — unofficial, AI-assisted port. Not affiliated with or endorsed by the original author.

1. **Reflection & Take-Downs:** I deeply reflect on the ECOT incident. As an AI-assisted "vibe coder," I will immediately delete files if the original authors ask.
2. **No Re-Distribution:** These ported builds are unverified, temporary fixes. Please do NOT re-upload or share them anywhere else.
3. **Do Not Pester Original Authors:** Never report bugs or pester original modders regarding issues from my unofficial ports.
4. **Full Credit & Respect:** I will always credit original creators on GitHub and prioritize their decisions above all else.
5. **Support Original Creators:** Instead of using my ports, please visit the original authors' Forge pages to leave kind words or tips.

---

## Changelog

The full changelog (2 entries) is in the [`changelog/`](changelog/) folder, 10 per file (higher number = newer, latest: [`CHANGELOG-001.md`](changelog/CHANGELOG-001.md)). Per-release summaries: [Releases](../../releases).

# Munitions Expert and 5 more (IcyClawz Client Mods)

**Munitions Expert** shows detailed ammo information. This repository also holds five small convenience mods. They work on their own, so **install only what you want**.

**Current target: SPT 5.0**

On SPT 4.1, use the [previous release (4.1)](https://github.com/danyhappy564-cmyk/Munitions-Expert-zzap--Bootleg-/releases/tag/4.1). Its source is on the [`4.1` branch](https://github.com/danyhappy564-cmyk/Munitions-Expert-zzap--Bootleg-/tree/refs/heads/4.1).

Original: [IcyClawz/ClientMods](https://github.com/IcyClawz/ClientMods). The flea market ammo label was added in this fork.

## What is included

| Mod | What it does |
|---|---|
| **MunitionsExpert** | Adds penetration, armor damage, fragmentation and more to the ammo information, colors the icon background by penetration class, and shows `[penetration/damage]` on flea market offers |
| **ItemAttributeFix** | Shows the exact value when you hover a shortened one. Recommended together with MunitionsExpert |
| **MagazineInspector** | Shows how many rounds a magazine holds, depending on your Mag Drills skill |
| **ItemSellPrice** | Shows what traders pay in the item window |
| **ItemContextMenuExt** | Changes fire mode, scope zoom and zeroing, and tactical devices from the right-click menu. Needs CustomInteractions |
| **CustomInteractions** | Lets other mods add entries to the right-click menu. Does nothing alone |

## Settings (F12)

| Mod | Setting | Default | Meaning |
|---|---|---|---|
| MunitionsExpert | Icon coloring | on | Colors the background by penetration class |
| MunitionsExpert | `Unarmored`, `Class 1` to `Class 6+` | purple, blue, cyan, green, yellow, orange, red | Color of each class |
| MunitionsExpert | `Show penetration/damage` | on | The `[penetration/damage]` label on flea offers |
| MunitionsExpert | `Text color` | `#b6c1c7` | Color of that label |
| ItemContextMenuExt | `Scale` | 1 | Size of the right-click menu |

## Install

Extract the zip of each mod you want (`IcyClawz.<name>-2.0.0.zip`) into the SPT folder. They are all client plugins with one DLL in `BepInEx/plugins/`.

## Build

```
dotnet build ClientMods.sln -c Release
```

Creates one zip per mod in `release/`. No game install needed.

## License

University of Illinois/NCSA Open Source License, same as the original. See [LICENSE](LICENSE).
