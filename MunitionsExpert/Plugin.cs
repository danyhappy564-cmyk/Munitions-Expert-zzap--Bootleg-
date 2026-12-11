using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using EFT.HandBook;
using EFT.InventoryLogic;
using EFT.UI;
using EFT.UI.DragAndDrop;
using HarmonyLib;
using System;
using System.Reflection;
using UnityEngine;

namespace IcyClawz.MunitionsExpert;

[BepInPlugin("com.IcyClawz.MunitionsExpert", "IcyClawz.MunitionsExpert", "2.0.0")]
[BepInDependency("com.sptushonka.core")]
public class Plugin : BasePlugin
{
    internal static new ManualLogSource Log { get; private set; }

    private static ConfigEntry<bool> ColorizeConfig { get; set; }
    private static ConfigEntry<ColorName>[] ArmorClassColorConfigs { get; set; }
    private static ConfigEntry<bool> FleaAmmoStatsConfig { get; set; }
    private static ConfigEntry<string> FleaAmmoStatsColorConfig { get; set; }

    public override void Load()
    {
        Log = base.Log;

        const string SECTION = "Colorize Icon Backgrounds";
        ColorizeConfig = Config.Bind(SECTION, "", true, new ConfigurationManagerAttributes { Order = 7 });
        ArmorClassColorConfigs = [
            Config.Bind(SECTION, "Unarmored", ColorName.Purple, new ConfigurationManagerAttributes { Order = 6 }),
            Config.Bind(SECTION, "Class 1", ColorName.Blue, new ConfigurationManagerAttributes { Order = 5 }),
            Config.Bind(SECTION, "Class 2", ColorName.Cyan, new ConfigurationManagerAttributes { Order = 4 }),
            Config.Bind(SECTION, "Class 3", ColorName.Green, new ConfigurationManagerAttributes { Order = 3 }),
            Config.Bind(SECTION, "Class 4", ColorName.Yellow, new ConfigurationManagerAttributes { Order = 2 }),
            Config.Bind(SECTION, "Class 5", ColorName.Orange, new ConfigurationManagerAttributes { Order = 1 }),
            Config.Bind(SECTION, "Class 6+", ColorName.Red, new ConfigurationManagerAttributes { Order = 0 }),
        ];

        const string FLEA_SECTION = "Flea Market Ammo Stats";
        FleaAmmoStatsConfig = Config.Bind(FLEA_SECTION, "Show penetration/damage", true,
            new ConfigDescription(
                "Draws [penetration/damage] over ammo and ammo pack icons in flea market offers.",
                null, new ConfigurationManagerAttributes { Order = 1 }));
        FleaAmmoStatsColorConfig = Config.Bind(FLEA_SECTION, "Text color", "#b6c1c7",
            new ConfigDescription(
                "Hex color of the overlay text, the same format the game uses in its own labels.",
                null, new ConfigurationManagerAttributes { Order = 0 }));

        ColorizeConfig.SettingChanged += RefreshViews;
        foreach (var entry in ArmorClassColorConfigs)
            entry.SettingChanged += RefreshViews;

        new StaticIconsPatch().Enable();
        new AmmoTemplatePatch().Enable();
        new GridItemViewPatch().Enable();
        new SelectableSlotItemViewPatch().Enable();
        new EntityIconPatch().Enable();
        new RagfairOfferItemViewPatch().Enable();
    }

    // 색 설정을 바꾸면 지금 열려 있는 칸도 다시 칠한다
    private static void RefreshViews(object sender, EventArgs args)
    {
        foreach (GridItemView view in UnityEngine.Object.FindObjectsOfType<GridItemView>())
        {
            if (Il2.Is<Ammo>(view.Item))
            {
                view.UpdateStaticInfo();
                view.UpdateInfo();
            }
        }
    }

    internal static bool Colorize => ColorizeConfig.Value;

    internal static bool ShowFleaAmmoStats => FleaAmmoStatsConfig.Value;

    internal static string FleaAmmoStatsColor => FleaAmmoStatsColorConfig.Value;

    internal static Color GetArmorClassColor(int index)
    {
        index = Mathf.Clamp(index, 0, ArmorClassColorConfigs.Length - 1);
        return ColorCache.Get(ArmorClassColorConfigs[index].Value);
    }
}

internal class StaticIconsPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod() =>
        AccessTools.Method(typeof(StaticIcons), nameof(StaticIcons.GetAttributeIcon));

    [PatchPrefix]
    private static bool PatchPrefix(ref Sprite __result, Il2CppSystem.Enum id)
    {
        // The id arrives boxed as EItemAttributeId, not Int32: Unbox<int>() threw here, the
        // exception escaped into the game's icon lookup and every attribute icon it asked for
        // came back empty - drawn as a plain white square (flea offer durability, examine rows).
        // Unbox as the enum it is, and never let a failure here take the game's own icon away.
        try
        {
            Sprite sprite = id == null ? null : IconCache.Get((int)id.Unbox<EItemAttributeId>());
            if (sprite == null)
                return true;
            __result = sprite;
            return false;
        }
        catch (Exception ex)
        {
            if (!_failed)
            {
                _failed = true;
                Plugin.Log?.LogError($"Attribute icon lookup failed, using the game's icons: {ex.Message}");
            }
            return true;
        }
    }

    private static bool _failed;
}

internal class AmmoTemplatePatch : ModulePatch
{
    protected override MethodBase GetTargetMethod() =>
        AccessTools.Method(typeof(AmmoTemplate), nameof(AmmoTemplate.GetCachedReadonlyQualities));

    // 종류마다 목록을 처음 만들 때 한 번만 덧붙인다
    [PatchPrefix]
    private static void PatchPrefix(AmmoTemplate __instance, out bool __state) =>
        __state = __instance._cachedQualities == null;

    [PatchPostfix]
    private static void PatchPostfix(AmmoTemplate __instance, bool __state)
    {
        if (__state)
            __instance.AddExtraAttributes();
    }
}

// 게임의 색칠 함수(UpdateColor)는 부르는 곳마다 풀려 들어가 있어 패치할 수 없다. 대신 칸이 배경색을 정하는 함수 뒤에 붙는다
internal abstract class ItemViewColorPatch : ModulePatch
{
    internal static void Colorize(ItemView view)
    {
        if (!Plugin.Colorize || Il2.As<Ammo>(view.Item) is not { PenetrationPower: > 0 } ammo)
            return;
        Color color = Plugin.GetArmorClassColor(ammo.AmmoTemplate.GetPenetrationArmorClass());
        view.BackgroundColor = color;
        view.OriginalBackgroundColor = color;
        if (!view.Highlighted && !view.HighlightedGlobally)
            view.ColorPanel.color = color;
    }
}

internal class GridItemViewPatch : ItemViewColorPatch
{
    protected override MethodBase GetTargetMethod() =>
        AccessTools.DeclaredMethod(typeof(GridItemView), nameof(GridItemView.UpdateStaticInfo));

    [PatchPostfix]
    private static void PatchPostfix(GridItemView __instance) => Colorize(__instance);
}

internal class SelectableSlotItemViewPatch : ItemViewColorPatch
{
    protected override MethodBase GetTargetMethod() =>
        AccessTools.DeclaredMethod(typeof(SelectableSlotItemView), nameof(SelectableSlotItemView.UpdateStaticInfo));

    [PatchPostfix]
    private static void PatchPostfix(SelectableSlotItemView __instance) => Colorize(__instance);
}

internal class EntityIconPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod() =>
        AccessTools.Method(typeof(EntityIcon), nameof(EntityIcon.Show));

    [PatchPostfix]
    private static void PatchPostfix(EntityIcon __instance, Item item)
    {
        if (!Plugin.Colorize || Il2.As<Ammo>(item) is not { PenetrationPower: > 0 } ammo || __instance._colorPanel == null)
            return;
        __instance._colorPanel.color = Plugin.GetArmorClassColor(ammo.AmmoTemplate.GetPenetrationArmorClass());
    }
}

// Flea market offers draw their item through RagfairOfferItemView, which hides the
// caption label the grid views use for the item name (UpdateInfo turns it off). That
// leaves a text element sitting unused on top of every offer icon, so borrow it to show
// the two numbers that actually decide a purchase.
internal class RagfairOfferItemViewPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod() =>
        AccessTools.DeclaredMethod(typeof(RagfairOfferItemView), nameof(RagfairOfferItemView.UpdateInfo));

    [PatchPostfix]
    private static void PatchPostfix(RagfairOfferItemView __instance)
    {
        // UpdateInfo has already switched the caption off for us, so anything that is not
        // ammo simply stays hidden - which is also what keeps pooled views from carrying a
        // stale overlay onto the next item they are reused for.
        // In this game build RagfairOfferItemView.UpdateInfo shares its native body with
        // AssembleBuildItemView.UpdateInfo, so this postfix also runs for the build screen. Only touch real offer views.
        if (!Il2.Is<RagfairOfferItemView>(__instance))
            return;
        if (!Plugin.ShowFleaAmmoStats || !__instance.IsSearched || __instance.Caption == null)
            return;
        if (GetAmmo(__instance.Item) is not { PenetrationPower: > 0 } ammo)
            return;
        __instance.Caption.text = $"<color={Plugin.FleaAmmoStatsColor}>[{ammo.PenetrationPower}/{ammo.Damage}]</color>";
        __instance.Caption.gameObject.SetActive(true);
    }

    // Most flea ammo is listed as packs, so read the round out of the box as well.
    private static Ammo GetAmmo(Item item)
    {
        if (Il2.Is(item, out Ammo ammo))
            return ammo;
        // GetItemAtPosition throws past the end of the stack, hence the count check.
        return Il2.Is(item, out AmmoBox box) && box.Count > 0 ? box.GetBulletAtPosition(0) : null;
    }
}
