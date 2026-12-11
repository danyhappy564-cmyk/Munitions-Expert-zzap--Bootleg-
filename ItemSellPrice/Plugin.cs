using BepInEx;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using EFT;
using EFT.InventoryLogic;
using EFT.Trading;
using EFT.UI;
using HarmonyLib;
using System.Reflection;

namespace IcyClawz.ItemSellPrice;

[BepInPlugin("com.IcyClawz.ItemSellPrice", "IcyClawz.ItemSellPrice", "2.0.0")]
[BepInDependency("com.sptushonka.core")]
public class Plugin : BasePlugin
{
    internal static ManualLogSource Logger { get; private set; }

    public override void Load()
    {
        Logger = Log;
        new TraderPatch().Enable();
        new ItemSpecificationPanelPatch().Enable();
    }
}

internal class TraderPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod() =>
        AccessTools.Constructor(typeof(Trader), [typeof(ITradingSession), typeof(Profile.TraderInfo)]);

    [PatchPostfix]
    private static void PatchPostfix(Trader __instance) => __instance.UpdateSupplyData();
}

// 아이템 정보창을 열 때 그 아이템에만 판매 가격 항목을 붙인다(아이템을 만들 때마다 하지 않는다)
internal class ItemSpecificationPanelPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod() =>
        AccessTools.Method(typeof(ItemSpecificationPanel), nameof(ItemSpecificationPanel.Show));

    [PatchPrefix]
    private static void PatchPrefix(ItemContext itemContext) => itemContext?.Item?.AddTraderOfferAttribute();
}
