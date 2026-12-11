using BepInEx;
using BepInEx.Unity.IL2CPP;
using EFT.InventoryLogic;
using EFT.UI;
using HarmonyLib;
using System.Reflection;

namespace IcyClawz.CustomInteractions;

[BepInPlugin("com.IcyClawz.CustomInteractions", "IcyClawz.CustomInteractions", "2.0.0")]
[BepInDependency("com.sptushonka.core")]
public class Plugin : BasePlugin
{
    public override void Load()
    {
        new ItemUiContextPatch().Enable();
        new InteractionButtonsContainerPatch().Enable();
    }
}

internal class ItemUiContextPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod() =>
        AccessTools.Method(typeof(ItemUiContext), nameof(ItemUiContext.GetItemContextInteractions));

    [PatchPostfix]
    private static void Postfix(ContextInteractions<EItemInfoButton> __result, ItemUiContext __instance, ItemContext itemContext)
    {
        if (__result == null || itemContext?.Item == null)
            return;
        foreach (var provider in CustomInteractionsManager.Providers)
        {
            var interactions = provider.GetCustomInteractions(__instance, itemContext.ViewType, itemContext.Item);
            if (interactions is null)
                continue;
            foreach (CustomInteraction interaction in interactions)
                __result._dynamicInteractions[interaction.Impl.Key] = interaction.Impl.ToGame();
        }
    }
}

internal class InteractionButtonsContainerPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod() =>
        AccessTools.Method(typeof(InteractionButtonsContainer), nameof(InteractionButtonsContainer.CreateDynamicContextButton));

    [PatchPrefix]
    private static bool Prefix(InteractionButtonsContainer __instance, DynamicContextInteraction interaction)
    {
        if (!CustomInteractionImpl.TryGet(interaction.Key, out CustomInteractionImpl impl))
            return true;
        __instance.AddCustomButton(impl);
        return false;
    }
}
