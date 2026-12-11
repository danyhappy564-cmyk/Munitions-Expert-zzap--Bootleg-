using BepInEx;
using BepInEx.Unity.IL2CPP;
using EFT.UI;
using HarmonyLib;
using System.Reflection;

namespace IcyClawz.ItemAttributeFix;

[BepInPlugin("com.IcyClawz.ItemAttributeFix", "IcyClawz.ItemAttributeFix", "2.0.0")]
[BepInDependency("com.sptushonka.core")]
public class Plugin : BasePlugin
{
    public override void Load() => new CompactCharacteristicPanelPatch().Enable();
}

internal class CompactCharacteristicPanelPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod() =>
        AccessTools.Method(typeof(CompactCharacteristicPanel), nameof(CompactCharacteristicPanel.SetValues));

    [PatchPostfix]
    private static void PatchPostfix(CompactCharacteristicPanel __instance)
    {
        var full = __instance.ItemAttribute?.FullStringValue;
        if (full != null)
            __instance._dataForTooltip = full.Invoke();
    }
}
