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

The full changelog (1 entry) is in the [`changelog/`](changelog/) folder, 10 per file (higher number = newer, latest: [`CHANGELOG-001.md`](changelog/CHANGELOG-001.md)). Per-release summaries: [Releases](../../releases).

# IcyClawz ClientMods (fork)

> **Original author · Original repository**
> **IcyClawz** — https://github.com/IcyClawz/ClientMods
>
> This repository is a **fork** of the original above. Its features are unchanged; it has only
> been **ported to build and run on SPT 4.1**. Forked at `2b9ed9f` (EFT 0.16.9.0.40087, SPT 4.0).
>
> One flea market ammunition overlay feature was added here (see "Added feature" below).

Currently targets **SPT 4.1**.

This repository contains **6 mods**, rather than one (the original author collected their client mods
in one solution). They are independent, so build only the ones you want.

| Project | Purpose | Dependency |
|---|---|---|
| `MunitionsExpert` | Adds ammunition attributes for penetration/armor damage/fragmentation/ricochet/durability burn/heat/misfire, colors icon backgrounds by penetration level, and overlays `[관통력/데미지]` (Penetration/Damage) on flea market offers | None |
| `ItemAttributeFix` | Fixes truncated values in compact attribute tooltips | None |
| `MagazineInspector` | Shows the ammunition count in magazines according to skill level | None |
| `ItemSellPrice` | Shows trader sell prices in item information windows | None |
| `CustomInteractions` | API that lets other mods add context menu entries (no standalone functionality) | None |
| `ItemContextMenuExt` | Adds fire mode / scope magnification and zeroing / tactical device toggles to the right-click menu | `CustomInteractions` |

If you only want `MunitionsExpert`, build only that project (see "Build" below).
Installing `ItemAttributeFix` alongside it is recommended — all attributes added by `MunitionsExpert`
use compact display, and vanilla truncates their tooltip values.

---

## Added feature — flea market ammunition [Penetration/Damage]

Overlays `[관통력/데미지]` (Penetration/Damage) on flea market offer icons. Works for individual rounds
and **ammunition packs (AmmoBox)** by reading the ammunition inside.

The patch attaches to `EFT.UI.DragAndDrop.RagfairOfferItemView.UpdateInfo()`. This method normally
disables `GridItemView.Caption` — used as the name label on grid items — for offer icons.
That means each offer already has **an unused text element**, which the mod reuses.

This design has two advantages.

- Creates no new GameObjects and does not alter prefab layouts
- `UpdateInfo` always disables the caption first, so **views reused from the object pool**
  cannot retain a previous ammunition overlay (for non-ammunition items, the mod does not
  enable it again, so it stays off)

Settings (BepInEx Configuration Manager → `com.IcyClawz.MunitionsExpert`):

| Setting | Default | Description |
|---|---|---|
| `Flea Market Ammo Stats` → `Show penetration/damage` | `true` | Turning it off disables the overlay entirely |
| `Flea Market Ammo Stats` → `Text color` | `#b6c1c7` | Hex color in the same format used by the game's own labels |

### Known interactions

`UIFixes`'s `BarterOfferPatches.ItemUpdateInfoPatch` also attaches a postfix to the same `UpdateInfo`
(confirmed in actual run logs). Neither postfix blocks the other; both execute. However,
if UIFixes uses the caption for barter offers, this mod may overwrite it on **ammunition barter offers**.
If that happens, turn off the setting above.

---

## Changes in the 4.1 port

4.1 distributes a **deobfuscated** client. The wiki has a 4.0→4.1 type mapping table,
but **no mapping table for member (field/method) names** — SPT's assembly tool restores names
by matching signatures at build time, so some members change and others do not.

### 1. 20 type names

All 573 identifiers in the source were compared against the wiki mapping table; these 20 matched.
(The rest already had readable names, so they are absent from the table and unchanged.)

| 4.0 | 4.1 |
|---|---|
| `AmmoItemClass` | `EFT.InventoryLogic.Ammo` |
| `BackendConfigSettingsClass` | `GlobalConfiguration` |
| `CacheResourcesPopAbstractClass` | `ResourcesCache` |
| `DynamicInteractionClass` | `EFT.UI.DynamicContextInteraction` |
| `FirearmLightStateStruct` | `LightsState` |
| `FirearmScopeStateStruct` | `ScopeState` |
| `GClass2340` | `InGameStatus` |
| `GClass3130` | `CurrencyUtil` |
| `GClass3752` | `EFT.UI.BaseContextInteractions` |
| `GClass3775` | `EFT.UI.BaseEmptyContextInteractions` |
| `GInterface396` | `ILightComponentTemplate` |
| `GInterface404` | `ISightComponentTemplate` |
| `ISession` | `IEftSession` |
| `ItemAttributeClass` | `ItemAttribute` |
| `ItemContextClass` | `DragItemContext` |
| `ItemInfoInteractionsAbstractClass<T>` | `EFT.UI.ContextInteractions<T>` |
| `MagazineItemClass` | `EFT.InventoryLogic.Magazine` |
| `SharedGameSettingsClass` | `SettingsManager` |
| `ThrowWeapItemClass` | `ThrowWeap` |
| `TraderClass` | `EFT.Trading.Trader` |

### 2. Member names — all checked against the actual 4.1 assembly

Without a member mapping table, each name was checked by directly opening the **actual SPT 4.1
`Assembly-CSharp.dll`**. **Access modifiers and overload counts** were checked too.
Finally, `MetadataLoadContext` was used to **reproduce the mod's exact reflection lookups**
and confirm that every result was non-`null`.

| 4.0 | 4.1 |
|---|---|
| `AmmoTemplate.CachedQualities` | `_cachedQualities` |
| `InteractionButtonsContainer.method_1` | `CreateContextButton` |
| `InteractionButtonsContainer.method_3` | `CreateDynamicContextButton` |
| `InteractionButtonsContainer.method_4` | `CloseSubMenu` |
| `InteractionButtonsContainer.method_5` | `BindButton` |
| `InteractionButtonsContainer.simpleContextMenuButton_0` | `_subMenuButton` |
| `CompactCharacteristicPanel.string_0` | `_dataForTooltip` |
| `ItemInfoInteractionsAbstractClass<T>.Dictionary_0` | `ContextInteractions<T>._dynamicInteractions` |
| `TraderClass.SupplyData_0` | `Trader._supplyData` |
| `DynamicInteractionClass.Action_0` | `DynamicContextInteraction._callback` |

### 3. Two issues that renaming alone does not fix

**(a) Four fields with changed access modifiers.** 4.1 exposes several formerly
`[SerializeField] private` fields as **public**. The original searched only with
`BindingFlags.NonPublic`, which **silently returns `null`** for them.

| Field | 4.1 access modifier |
|---|---|
| `GridItemView.Caption` | `public` |
| `EntityIcon._colorPanel` | `public` |
| `InteractionButtonsContainer._buttonsContainer` | `public` |
| `InteractionButtonsContainer._buttonTemplate` | `public` |

All field lookups now consistently use `Public | NonPublic | Instance`.

**(b) An overload conflict created by deobfuscation.** Two methods with **different names**
in 4.0, `method_0<T>` and `method_1`, are **both named `CreateContextButton`** in 4.1.
Calling `GetMethod("CreateContextButton", ...)` by name alone throws
`AmbiguousMatchException` and breaks the entire static constructor of
`InteractionButtonsContainerExtensions`, disabling all context menu extensions. The lookup
now specifies all 9 argument types to select the intended overload.

These are issues that **would never have been caught by only replacing type names from the wiki table**.

### 4. Removed the prepatcher

`CustomInteractions.Prepatch` directly modified `Assembly-CSharp.dll` during the BepInEx
preloader stage. It did two things:

1. Made `DynamicInteractionClass.Action_0` `protected` and non-readonly so subclasses
   could assign it directly
2. Made the constructor's `callback` argument optional, allowing two-argument `base(id, id)` calls

**Leaving this unchanged breaks loading in 4.1.** `assembly.MainModule.GetType("DynamicInteractionClass")`
returns `null`, because in 4.1 the type is in `EFT.UI` rather than the global namespace,
and Cecil's `GetType` requires the fully qualified name including the namespace.

It could have been repaired, but **neither modification is needed in 4.1**. The actual assembly
shows that `DynamicContextInteraction._callback` is already `public` and not readonly
(making item 1 unnecessary). An explicit `base(id, id, null)` also removes the need for item 2.
The project was therefore deleted. Keeping it would be harmful: it would **narrow** an already
`public` game field to `protected`, potentially breaking other mods that read it directly through IL.

> **When upgrading**: **delete** the old `IcyClawz.CustomInteractions.Prepatch.dll`
> left in `BepInEx\patchers\`. Leaving it there crashes the preloader due to the `null`
> described above.

This also removes the need for `Shared\Assembly-CSharp-CustomInteractions.dll`
(the prepatched copy of the game assembly) previously referenced by `CustomInteractions`.
It now references the installation's `Assembly-CSharp.dll` directly.

---

## 5. Moved icons out of resx (the cause of broken inspection windows)

Symptoms: inspecting ammunition opens a window still titled `EXAMINE : {0}`, with `Blablabla`
for the name, blank attribute values, and **a nonfunctional close button**.

The cause was how the three icons (`ArmorDamage` / `FragmentationChance` / `RicochetChance`)
were stored.

1. The original stored these PNGs in `Resources.resx` as `System.Drawing.Bitmap`
2. Recent .NET SDKs removed BinaryFormatter-based resource writing, so building unchanged
   fails with `MSB3822`/`MSB3823`
3. `GenerateResourceUsePreserializedResources` was enabled to address that — **this is the trap**.
   It writes `System.Resources.Extensions.DeserializingResourceReader` as the reader/set type
   in the `.resources` header and requires that assembly at runtime.
   **BepInEx does not supply `System.Resources.Extensions.dll`**
4. → `Properties.Resources.ArmorDamage` throws → the `IconCache` static constructor throws
   `TypeInitializationException` → the `StaticIcons.GetAttributeIcon` **prefix throws every time
   it is called** → game inspection window setup aborts → the title remains a format string
   and the close handler is never attached

Fix: removed resx / `System.Drawing` entirely, **embedded the raw PNG bytes**, and load them
with `Texture2D.LoadImage`. Both dependencies are gone, also allowing this project to move
to `netstandard2.1`.

Additionally, `IconCache` **never lets exceptions escape now**. If an icon fails to load,
it logs and returns `null`; the game then falls back to its own icon lookup (which only logs
if an icon is missing). Since this incident confirmed that throwing inside a Harmony prefix
can break the entire UI, even a repeat of this failure will leave the inspection window functional.

Verified from build output:

```
target: .NETStandard,Version=v2.1
  resource: IcyClawz.MunitionsExpert.Resources.ArmorDamage.png
  resource: IcyClawz.MunitionsExpert.Resources.FragmentationChance.png
  resource: IcyClawz.MunitionsExpert.Resources.RicochetChance.png
ok ...ArmorDamage.png         649 bytes  pngSignature=True  identicalToSourceFile=True
ok ...FragmentationChance.png  733 bytes  pngSignature=True  identicalToSourceFile=True
ok ...RicochetChance.png       681 bytes  pngSignature=True  identicalToSourceFile=True
```

The DLL no longer contains any `System.Resources.*` / `System.Drawing*` strings.

---

## Build configuration was also overhauled

- **Every project referenced `..\Shared\*.dll`** — a folder absent from the repository that had
  to be filled manually. A fresh clone broke all references without explaining what was missing.
  `Directory.Build.props` now uses `SptRoot` to reference the actual installation
  (default `E:\SPT 4.1`; override with `-p:SptRoot=...` or an environment variable)
- If `SptRoot` is not an SPT installation, the build fails with **one explanatory error**
  instead of dozens of "type not found" lines
- `net472` → `netstandard2.1` (the SPT 4.1 client plugin target), for all 6 projects.
  `System.Drawing`, which held `MunitionsExpert` back, was removed by changing icon handling
- `ItemContextMenuExt` referenced `IcyClawz.CustomInteractions.dll` as a file, but it is a project
  in the same solution, so this was replaced with `ProjectReference`
- Added a `Unity.TextMeshPro` reference to `MunitionsExpert` (for the overlay above)
- Added automatic copying to `BepInEx\plugins\` after building (absent from the original)

## Build

All 6:

```
dotnet build ClientMods.sln -c Release
dotnet build ClientMods.sln -c Release -p:"SptRoot=D:\내 SPT 경로"
```

Only `MunitionsExpert` (recommended combination):

```
dotnet build MunitionsExpert/MunitionsExpert.csproj ItemAttributeFix/ItemAttributeFix.csproj -c Release
```

Building **copies the 6 DLLs directly into `$(SptRoot)\BepInEx\plugins\`.**
The original had no automatic copy; you had to move all 6 manually from `bin\Release\`.

Files are placed flat, directly under plugins, matching the distribution from the hub. This lets
subsequent builds overwrite the existing installation instead of leaving two copies that BepInEx
rejects due to duplicate GUIDs.

To skip copying:

```
dotnet build ClientMods.sln -c Release -p:CopyToSpt=false
```

---

## Verified / not verified

| | Status |
|---|---|
| 20 type mappings | **Confirmed** — all compared against the wiki's 4.0→4.1 table |
| 10 member name mappings | **Confirmed** — actual 4.1 `Assembly-CSharp.dll` metadata |
| Every member located by name exists in 4.1 | **Confirmed** — all 23 lookups reproduced with `MetadataLoadContext`, checking for `null` and exceptions too |
| Field access modifiers | **Confirmed** — identified and fixed the 4 fields changed to public |
| Method overload ambiguity | **Confirmed** — found one case, `CreateContextButton`, and selected it by signature |
| Full compilation against the actual 4.1 `Assembly-CSharp.dll` | **Passed** — all 6 projects, 0 errors |
| In-game verification | **Not performed** |

The only remaining warnings are two `CS0618` lines in `MagazineInspector` (`InGameStatus.InRaid`
is marked obsolete in 4.1). This is unchanged original code and does not affect functionality.

### If it does not work, start here

- **Flea market overlay is missing**: check the log for `Enabled patch RagfairOfferItemViewPatch`
  to confirm that `RagfairOfferItemViewPatch` attached. If it attached but is invisible,
  `GridItemView.Caption`'s RectTransform may have moved outside the 64×64 icon
- **Context menu entries disappeared**: check for `AmbiguousMatchException` or
  `NullReferenceException` in the log. A client build newer than 4.1.5 may have changed
  the names/signatures in section 3 again
- **The game will not start at all**: check for a leftover
  `BepInEx\patchers\IcyClawz.CustomInteractions.Prepatch.dll` (section 4 above)
- **Inspection window says `EXAMINE : {0}` / `Blablabla` and will not close**: this is the issue in section 5.
  An old `IcyClawz.MunitionsExpert.dll` is still installed — rebuild and overwrite it

---

## License

Same as the original (University of Illinois/NCSA Open Source License; see `LICENSE`).
