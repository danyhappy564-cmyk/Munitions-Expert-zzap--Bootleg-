using BepInEx;
using BepInEx.Unity.IL2CPP;
using EFT.InventoryLogic;
using EFT.UI;
using HarmonyLib;
using System.Reflection;

namespace IcyClawz.MagazineInspector;

[BepInPlugin("com.IcyClawz.MagazineInspector", "IcyClawz.MagazineInspector", "2.0.0")]
[BepInDependency("com.sptushonka.core")]
public class Plugin : BasePlugin
{
    public override void Load() => new ItemSpecificationPanelPatch().Enable();
}

// 아이템 정보창을 열 때 그 탄창의 "최대 장탄" 항목만 바꾼다(탄창을 만들 때마다 하지 않는다)
internal class ItemSpecificationPanelPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod() =>
        AccessTools.Method(typeof(ItemSpecificationPanel), nameof(ItemSpecificationPanel.Show));

    [PatchPrefix]
    private static void PatchPrefix(ItemContext itemContext) =>
        Il2.As<Magazine>(itemContext?.Item)?.AddAmmoCountAttribute();
}
