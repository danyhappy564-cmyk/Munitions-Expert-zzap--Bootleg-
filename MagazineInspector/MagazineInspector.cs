using Comfort.Common;
using EFT;
using EFT.InventoryLogic;
using EFT.Settings;
using SPTushonka.Reflection.Utils;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace IcyClawz.MagazineInspector;

internal static class MagazineClassExtensions
{
    private const string MarkerName = "IcyClawz.LoadedAmmo";

    private static readonly Dictionary<string, string> DisplayNames = new()
    {
        ["ch"] = "上膛弹药",
        ["cz"] = "Nabité střelivo",
        ["en"] = "Loaded ammo",
        ["es"] = "Munición cargada",
        ["es-mx"] = "Munición cargada",
        ["fr"] = "Munitions chargées",
        ["ge"] = "Geladene Munition",
        ["hu"] = "Töltött lőszer",
        ["it"] = "Munizioni caricate",
        ["jp"] = "装填弾薬",
        ["kr"] = "장전 탄약",
        ["pl"] = "Załadowana amunicja",
        ["po"] = "Munição carregada",
        ["ru"] = "Заряженные боеприпасы",
        ["sk"] = "Nabitá munícia",
        ["tu"] = "Yüklü mühimmat",
    };

    private static Profile ActiveProfile =>
        InGameStatus.InRaid ? GamePlayerOwner.MyPlayer.Profile : ClientAppUtils.GetClientApp().GetClientBackEndSession().Profile;

    public static void AddAmmoCountAttribute(this Magazine magazine)
    {
        ItemAttribute attribute = null;
        for (int i = 0; i < magazine.Attributes.Count && attribute == null; i++)
            if (magazine.Attributes[i].Id?.ToString() == nameof(EItemAttributeId.MaxCount))
                attribute = magazine.Attributes[i];
        if (attribute == null || attribute.Name == MarkerName)
            return;

        attribute.Name = MarkerName;
        attribute.DisplayNameFunc = (Func<string>)(() =>
        {
            string language = Singleton<SettingsManager>.Instance?.Game?.Settings?.Language?.Value;
            return language != null && DisplayNames.TryGetValue(language, out string name) ? name : DisplayNames["en"];
        });
        attribute.Base = (Func<float>)(() => GetAmmoCount(magazine, ActiveProfile, out _) ?? 0f);
        attribute.StringValue = (Func<string>)(() => $"{GetAmmoCount(magazine, ActiveProfile, out _)?.ToString() ?? "?"}/{magazine.MaxCount}");
        attribute.FullStringValue = (Func<string>)(() =>
        {
            int? ammoCount = GetAmmoCount(magazine, ActiveProfile, out bool magChecked);
            if (!magChecked)
                return "";
            // 먼저 나가는 탄(맨 위)부터 적는다
            List<string> lines = [];
            foreach (Item cartridge in magazine.Cartridges.Items.ToManagedList())
            {
                string count = ammoCount is not null ? cartridge.StackObjectsCount.ToString() : "?";
                string name = ActiveProfile.Examined(cartridge) ? cartridge.LocalizedName() : "Unknown item".Localized();
                lines.Insert(0, $"{count} × {name}");
            }
            return string.Join(Environment.NewLine, lines);
        });
    }

    private static int? GetAmmoCount(Magazine magazine, Profile profile, out bool magChecked)
    {
        if (!InGameStatus.InRaid || magazine.Count == 0)
        {
            magChecked = true;
            return magazine.Count;
        }
        magChecked = profile.IsCheckedMagazines(magazine.Id);
        if (!magChecked)
            return null;
        bool equipped = false;
        foreach (Slot slot in profile.Inventory.Equipment.GetAllSlots().ToManagedList())
            equipped |= Il2.Same(slot.ContainedItem, magazine);
        if (magazine.Count >= (equipped ? magazine.MaxCount - 1 : magazine.MaxCount))
            return magazine.Count;
        int skill = Mathf.Max(Mathf.Max(profile.MagDrillsMastering, profile.CheckedMagazineSkillLevel(magazine.Id)), magazine.CheckOverride);
        return skill > 1 || (skill == 1 && magazine.MaxCount <= 10) ? magazine.Count : null;
    }
}
