using Comfort.Common;
using EFT;
using EFT.InventoryLogic;
using EFT.UI;
using EFT.Utilities;
using IcyClawz.CustomInteractions;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

using GlobalEvents = EFT.UI.BaseContextInteractions;

namespace IcyClawz.ItemContextMenuExt;

internal sealed class CustomInteractionsProvider : ICustomInteractionsProvider
{
    private const string IconsPrefix = "Characteristics/Icons/";
    private static Sprite GetIcon(EItemAttributeId id) =>
        EFTHardSettings.Instance.StaticIcons.GetAttributeIcon(Il2CppSystem.Enum.ToObject(Il2CppType.Of<EItemAttributeId>(), (int)id).Cast<Il2CppSystem.Enum>());

    private static int GetModesCount(LightComponent component) =>
        Il2.As<LightLaserTemplate>(component.Item.Template)?.ModesCount ?? 1;

    public IEnumerable<CustomInteraction> GetCustomInteractions(ItemUiContext context, EItemViewType viewType, Item item)
    {
        if (viewType is EItemViewType.Inventory)
        {
            FireModeComponent fireModeComponent = item.GetItemComponent<FireModeComponent>();
            if (fireModeComponent != null)
                return GetFireModeInteractions(context, fireModeComponent);

            SightComponent sightComponent = item.GetItemComponent<SightComponent>();
            if (sightComponent != null)
                return GetSightInteractions(context, sightComponent);

            LightComponent lightComponent = item.GetItemComponent<LightComponent>();
            if (lightComponent != null)
                return GetLightInteractions(context, lightComponent);
        }
        return [];
    }

    private IEnumerable<CustomInteraction> GetFireModeInteractions(ItemUiContext context, FireModeComponent component)
    {
        if (component.AvailableEFireModes.Length > 1)
        {
            yield return new(context)
            {
                Caption = () => "Firing mode",
                Icon = () => GetIcon(EItemAttributeId.Weapon),
                SubMenu = () => GetFireModeSubInteractions(context, component),
            };
        }
    }

    private IEnumerable<CustomInteraction> GetFireModeSubInteractions(ItemUiContext context, FireModeComponent component)
    {
        foreach (Weapon.EFireMode fireMode in component.AvailableEFireModes.ToArray())
        {
            yield return new(context)
            {
                Caption = () => fireMode.ToString().Localized(),
                Action = () =>
                {
                    Singleton<GUISounds>.Instance.PlayUISound(EUISoundType.MenuContextMenu);
                    ComponentUtils.SetFireMode(component, fireMode);
                },
                Enabled = () => fireMode != component.FireMode,
            };
        }
    }

    private IEnumerable<CustomInteraction> GetSightInteractions(ItemUiContext context, SightComponent component)
    {
        if (component.ScopesCount > 1)
        {
            yield return new(context)
            {
                Caption = () => "Active scope",
                Icon = () => GetIcon(EItemAttributeId.EncodeState),
                SubMenu = () => GetScopeIndexSubInteractions(context, component),
            };
        }
        if (component.GetScopeModesCount(component.SelectedScope) > 1)
        {
            yield return new(context)
            {
                Caption = () => "Active mode",
                Icon = () => GetIcon(EItemAttributeId.EncodeState),
                SubMenu = () => GetScopeModeSubInteractions(context, component),
            };
        }
        if (component.GetScopeCalibrationDistances(component.SelectedScope).Length > 1)
        {
            yield return new(context)
            {
                Caption = () => "Zero distance",
                Icon = () => GetIcon(EItemAttributeId.EncodeState),
                SubMenu = () => GetScopeCalibSubInteractions(context, component),
            };
        }
    }

    private IEnumerable<CustomInteraction> GetScopeIndexSubInteractions(ItemUiContext context, SightComponent component)
    {
        foreach (int scopeIndex in Enumerable.Range(0, component.ScopesCount))
        {
            yield return new(context)
            {
                Caption = () => $"Scope {scopeIndex + 1}",
                Action = () =>
                {
                    Singleton<GUISounds>.Instance.PlayUISound(EUISoundType.MenuContextMenu);
                    ComponentUtils.SetScopeIndex(component, scopeIndex);
                },
                Enabled = () => scopeIndex != component.SelectedScope,
            };
        }
    }

    private IEnumerable<CustomInteraction> GetScopeModeSubInteractions(ItemUiContext context, SightComponent component)
    {
        int scopeIndex = component.SelectedScope;
        float[] scopeZooms = Il2.As<SightModTemplate>(component.Item.Template)?.Zooms[scopeIndex]?.ToArray() ?? [];
        foreach (int scopeMode in Enumerable.Range(0, component.GetScopeModesCount(scopeIndex)))
        {
            float scopeZoom = scopeMode < scopeZooms.Length ? scopeZooms[scopeMode] : 0f;
            yield return new(context)
            {
                Caption = () => $"Mode {scopeMode + 1} ({scopeZoom}x)",
                Action = () =>
                {
                    Singleton<GUISounds>.Instance.PlayUISound(EUISoundType.MenuContextMenu);
                    ComponentUtils.SetScopeMode(component, scopeMode);
                },
                Enabled = () => scopeMode != component.ScopesSelectedModes[scopeIndex],
            };
        }
    }

    private IEnumerable<CustomInteraction> GetScopeCalibSubInteractions(ItemUiContext context, SightComponent component)
    {
        int scopeIndex = component.SelectedScope;
        int[] scopeCalibDistances = component.GetScopeCalibrationDistances(scopeIndex);
        foreach (int scopeCalibIndex in Enumerable.Range(0, scopeCalibDistances.Length))
        {
            yield return new(context)
            {
                Caption = () => $"{scopeCalibDistances[scopeCalibIndex]}",
                Action = () =>
                {
                    Singleton<GUISounds>.Instance.PlayUISound(EUISoundType.MenuContextMenu);
                    ComponentUtils.SetScopeCalibIndex(component, scopeCalibIndex);
                },
                Enabled = () => scopeCalibIndex != component.ScopesCurrentCalibPointIndexes[scopeIndex],
            };
        }
    }

    private IEnumerable<CustomInteraction> GetLightInteractions(ItemUiContext context, LightComponent component)
    {
        yield return new(context)
        {
            Caption = () => component.IsActive ? "Turn off" : "Turn on",
            Icon = () => ResourcesCache.Pop<Sprite>(IconsPrefix + (component.IsActive ? "TurnOff" : "TurnOn")),
            Action = () =>
            {
                Singleton<GUISounds>.Instance.PlayUISound(EUISoundType.MenuContextMenu);
                ComponentUtils.SetLightActive(component, !component.IsActive);
                GlobalEvents.RequestGlobalRedraw();
            },
        };
        if (GetModesCount(component) > 1)
        {
            yield return new(context)
            {
                Caption = () => "Active mode",
                Icon = () => GetIcon(EItemAttributeId.EncodeState),
                SubMenu = () => GetLightModeSubInteractions(context, component),
            };
        }
    }

    private IEnumerable<CustomInteraction> GetLightModeSubInteractions(ItemUiContext context, LightComponent component)
    {
        foreach (int lightMode in Enumerable.Range(0, GetModesCount(component)))
        {
            yield return new(context)
            {
                Caption = () => $"Mode {lightMode + 1}",
                Action = () =>
                {
                    Singleton<GUISounds>.Instance.PlayUISound(EUISoundType.MenuContextMenu);
                    ComponentUtils.SetLightMode(component, lightMode);
                },
                Enabled = () => lightMode != component.SelectedMode,
            };
        }
    }
}

internal static class ComponentUtils
{
    private static Player.FirearmController FirearmInHands()
    {
        Player player = GamePlayerOwner.MyPlayer;
        return player != null ? Il2.As<Player.FirearmController>(player.HandsController) : null;
    }

    public static void SetFireMode(FireModeComponent component, Weapon.EFireMode fireMode)
    {
        if (FirearmInHands() is { } fc && Il2.Same(component.Item, fc.Item))
        {
            if (fc.Item.MalfState.State is not Weapon.EMalfunctionState.None)
            {
                fc.FirearmsAnimator.MisfireSlideUnknown(false);
                GamePlayerOwner.MyPlayer.InventoryController.ExamineMalfunction(fc.Item, false);
                return;
            }

            fc.ChangeFireMode(fireMode);
            return;
        }

        component.SetFireMode(fireMode);
    }

    public static void SetScopeIndex(SightComponent component, int scopeIndex)
    {
        SetScopeState(component, new()
        {
            Id = component.Item.Id,
            ScopeIndexInsideSight = scopeIndex,
            ScopeMode = component.ScopesSelectedModes[scopeIndex],
            ScopeCalibrationIndex = component.ScopesCurrentCalibPointIndexes[scopeIndex],
        });
    }

    public static void SetScopeMode(SightComponent component, int scopeMode)
    {
        int scopeIndex = component.SelectedScope;
        SetScopeState(component, new()
        {
            Id = component.Item.Id,
            ScopeIndexInsideSight = scopeIndex,
            ScopeMode = scopeMode,
            ScopeCalibrationIndex = component.ScopesCurrentCalibPointIndexes[scopeIndex],
        });
    }

    public static void SetScopeCalibIndex(SightComponent component, int scopeCalibIndex)
    {
        int scopeIndex = component.SelectedScope;
        SetScopeState(component, new()
        {
            Id = component.Item.Id,
            ScopeIndexInsideSight = scopeIndex,
            ScopeMode = component.ScopesSelectedModes[scopeIndex],
            ScopeCalibrationIndex = scopeCalibIndex,
        });
    }

    private static void SetScopeState(SightComponent component, ScopeState scopeState)
    {
        if (FirearmInHands() is { } fc && component.Item.IsChildOf(fc.Item))
        {
            fc.SetScopeMode(new Il2CppReferenceArray<ScopeState>([scopeState]));
            return;
        }

        int scopeIndex = scopeState.ScopeIndexInsideSight;
        component.SelectedScope = scopeIndex;
        component.ScopesSelectedModes[scopeIndex] = scopeState.ScopeMode;
        component.ScopesCurrentCalibPointIndexes[scopeIndex] = scopeState.ScopeCalibrationIndex;
    }

    public static void SetLightActive(LightComponent component, bool isActive)
    {
        SetLightState(component, new()
        {
            Id = component.Item.Id,
            IsActive = isActive,
            LightMode = component.SelectedMode,
        });
    }

    public static void SetLightMode(LightComponent component, int lightMode)
    {
        SetLightState(component, new()
        {
            Id = component.Item.Id,
            IsActive = component.IsActive,
            LightMode = lightMode,
        });
    }

    private static void SetLightState(LightComponent component, LightsState lightState)
    {
        if (FirearmInHands() is { } fc && component.Item.IsChildOf(fc.Item))
        {
            fc.SetLightsState(new Il2CppReferenceArray<LightsState>([lightState]));
            return;
        }

        component.IsActive = lightState.IsActive;
        component.SelectedMode = lightState.LightMode;

        Player player = GamePlayerOwner.MyPlayer;
        if (player != null)
        {
            foreach (TacticalComboVisualController tcvc in player.GetComponentsInChildren<TacticalComboVisualController>())
            {
                if (Il2.Same(tcvc.LightMod, component))
                {
                    tcvc.UpdateBeams();
                    break;
                }
            }
        }
    }
}