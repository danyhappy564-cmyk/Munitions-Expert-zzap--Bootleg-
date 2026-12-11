using BepInEx;
using BepInEx.Configuration;
using BepInEx.Unity.IL2CPP;
using EFT.UI;
using IcyClawz.CustomInteractions;
using HarmonyLib;
using System.Reflection;

namespace IcyClawz.ItemContextMenuExt;

[BepInPlugin("com.IcyClawz.ItemContextMenuExt", "IcyClawz.ItemContextMenuExt", "2.0.0")]
[BepInDependency("com.sptushonka.core")]
[BepInDependency("com.IcyClawz.CustomInteractions")]
public class Plugin : BasePlugin
{
    private static ConfigEntry<float> ScaleConfig { get; set; }

    public override void Load()
    {
        const string SECTION = "Item Context Menu";
        ScaleConfig = Config.Bind(SECTION, "Scale", 1f);
        new ItemUiContextPatch().Enable();
        CustomInteractionsManager.Register(new CustomInteractionsProvider());
    }

    internal static float Scale => ScaleConfig.Value;
}

internal class ItemUiContextPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod() =>
        AccessTools.Method(typeof(ItemUiContext), nameof(ItemUiContext.ShowContextMenu));

    [PatchPostfix]
    private static void Postfix(ItemUiContext __instance) =>
        __instance.ContextMenu.Transform.localScale = new(Plugin.Scale, Plugin.Scale, 1f);
}
