using Comfort.Common;
using EFT;
using EFT.InventoryLogic;
using Il2CppInterop.Runtime;
using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace IcyClawz.MunitionsExpert;

internal enum ColorName
{
    Blue, Brown, Cyan, Gray, Green, Magenta, Orange, Pink, Purple, Red, Silver, Tan, Violet, Yellow
}

internal static class ColorCache
{
    private const byte ALPHA = 38;
    private static readonly Dictionary<ColorName, Color> Cache = new()
    {
        [ColorName.Blue] = new Color32(0, 60, 170, ALPHA),
        [ColorName.Brown] = new Color32(140, 85, 30, ALPHA),
        [ColorName.Cyan] = new Color32(0, 150, 150, ALPHA),
        [ColorName.Gray] = new Color32(70, 70, 70, ALPHA),
        [ColorName.Green] = new Color32(70, 140, 0, ALPHA),
        [ColorName.Magenta] = new Color32(215, 0, 100, ALPHA),
        [ColorName.Orange] = new Color32(140, 70, 0, ALPHA),
        [ColorName.Pink] = new Color32(215, 120, 150, ALPHA),
        [ColorName.Purple] = new Color32(120, 40, 135, ALPHA),
        [ColorName.Red] = new Color32(170, 20, 0, ALPHA),
        [ColorName.Silver] = new Color32(150, 150, 150, ALPHA),
        [ColorName.Tan] = new Color32(175, 145, 100, ALPHA),
        [ColorName.Violet] = new Color32(80, 50, 180, ALPHA),
        [ColorName.Yellow] = new Color32(170, 170, 0, ALPHA),
    };

    public static Color Get(ColorName name) => Cache.TryGetValue(name, out Color color) ? color : default;
}

// 게임의 항목 번호(EItemAttributeId) 뒤쪽 빈 번호를 쓴다
internal enum EAmmoExtraAttributeId
{
    ArmorDamage = 10001, FragmentationChance, RicochetChance
}

internal static class AttributeId
{
    public static Il2CppSystem.Enum ToGame(this EItemAttributeId id) =>
        Il2CppSystem.Enum.ToObject(Il2CppType.Of<EItemAttributeId>(), (int)id).Cast<Il2CppSystem.Enum>();

    public static Il2CppSystem.Enum ToGame(this EAmmoExtraAttributeId id) => ((EItemAttributeId)(int)id).ToGame();
}

internal static class IconCache
{
    private static readonly Dictionary<int, Sprite> Cache = [];
    private static bool Loaded;

    public static Sprite Get(int id)
    {
        if (!Loaded)
            Load();
        return Cache.TryGetValue(id, out Sprite sprite) ? sprite : default;
    }

    // Deliberately cannot throw. Get is called from a Harmony prefix on
    // StaticIcons.GetAttributeIcon, which the game calls while it is building the examine
    // window; an exception escaping here leaves that window half-drawn, with its title stuck
    // on the raw "EXAMINE : {0}" format string and its close button dead. Returning null
    // instead just hands the id back to the game's own icon lookup, which only logs.
    private static void Load()
    {
        Loaded = true;
        foreach (EAmmoExtraAttributeId id in Enum.GetValues(typeof(EAmmoExtraAttributeId)))
        {
            try
            {
                Cache[(int)id] = LoadSprite(id.ToString());
            }
            catch (Exception ex)
            {
                Plugin.Log?.LogError($"Could not load the {id} icon: {ex}");
            }
        }
    }

    // The icons used to travel in Resources.resx as System.Drawing.Bitmap. That pulled in
    // System.Drawing (which pinned the project to net472) and, on modern SDKs, the
    // preserialized resource writer - which stamps System.Resources.Extensions into the
    // .resources header and needs that assembly at runtime. BepInEx never ships it, so
    // reading the icons threw and took the examine window down with it. Raw PNG bytes and
    // Texture2D.LoadImage need neither.
    private static Sprite LoadSprite(string name)
    {
        string path = $"IcyClawz.MunitionsExpert.Resources.{name}.png";
        using Stream stream = typeof(IconCache).Assembly.GetManifestResourceStream(path)
            ?? throw new InvalidOperationException($"embedded resource {path} is missing");
        byte[] png = new byte[stream.Length];
        for (int read = 0; read < png.Length;)
        {
            int count = stream.Read(png, read, png.Length - read);
            if (count <= 0)
                throw new InvalidOperationException($"embedded resource {path} ended after {read} of {png.Length} bytes");
            read += count;
        }
        Texture2D texture = new(2, 2, TextureFormat.RGBA32, false);
#pragma warning disable P5017 // LoadImage는 배열을 읽기만 한다
        if (!texture.LoadImage(png))
#pragma warning restore P5017
            throw new InvalidOperationException($"embedded resource {path} is not a readable PNG");
        // 화면이 바뀔 때 게임이 안 쓰는 그림으로 보고 지우지 않게 한다
        texture.hideFlags = HideFlags.HideAndDontSave;
        Sprite sprite = Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height), Vector2.zero);
        sprite.hideFlags = HideFlags.HideAndDontSave;
        return sprite;
    }
}

internal static class AmmoTemplateExtensions
{
    public static void AddExtraAttributes(this AmmoTemplate instance)
    {
        instance.SafelyAddQualityToList(new ItemAttribute(EAmmoExtraAttributeId.ArmorDamage.ToGame())
        {
            Name = EAmmoExtraAttributeId.ArmorDamage.ToString(),
            DisplayNameFunc = (Func<string>)(() => "Armor damage"),
            Base = (Func<float>)(() => instance.ArmorDamage),
            StringValue = (Func<string>)(() => $"{instance.ArmorDamage}%"),
            DisplayType = (Func<EItemAttributeDisplayType>)(() => EItemAttributeDisplayType.Compact),
        });

        instance.SafelyAddQualityToList(new ItemAttribute(EItemAttributeId.DurabilityBurn.ToGame())
        {
            Name = EItemAttributeId.DurabilityBurn.GetName(),
            Base = (Func<float>)(() => instance.DurabilityBurnModificator - 1f),
            StringValue = (Func<string>)(() => $"{(instance.DurabilityBurnModificator - 1f) * 100f:F1}%"),
            DisplayType = (Func<EItemAttributeDisplayType>)(() => EItemAttributeDisplayType.Compact),
            LabelVariations = EItemAttributeLabelVariations.Colored,
            LessIsGood = true,
        });

        instance.SafelyAddQualityToList(new ItemAttribute(EItemAttributeId.HeatFactor.ToGame())
        {
            Name = EItemAttributeId.HeatFactor.GetName(),
            Base = (Func<float>)(() => instance.HeatFactor - 1f),
            StringValue = (Func<string>)(() => $"{(instance.HeatFactor - 1f) * 100f:F1}%"),
            DisplayType = (Func<EItemAttributeDisplayType>)(() => EItemAttributeDisplayType.Compact),
            LabelVariations = EItemAttributeLabelVariations.Colored,
            LessIsGood = true,
        });

        instance.SafelyAddQualityToList(new ItemAttribute(EAmmoExtraAttributeId.FragmentationChance.ToGame())
        {
            Name = EAmmoExtraAttributeId.FragmentationChance.ToString(),
            DisplayNameFunc = (Func<string>)(() => "Fragmentation chance"),
            Base = (Func<float>)(() => instance.FragmentationChance),
            StringValue = (Func<string>)(() => $"{instance.FragmentationChance * 100f:F1}%"),
            DisplayType = (Func<EItemAttributeDisplayType>)(() => EItemAttributeDisplayType.Compact),
        });

        instance.SafelyAddQualityToList(new ItemAttribute(EAmmoExtraAttributeId.RicochetChance.ToGame())
        {
            Name = EAmmoExtraAttributeId.RicochetChance.ToString(),
            DisplayNameFunc = (Func<string>)(() => "Ricochet chance"),
            Base = (Func<float>)(() => instance.RicochetChance),
            StringValue = (Func<string>)(() => $"{(instance.RicochetChance * 100f):F1}%"),
            DisplayType = (Func<EItemAttributeDisplayType>)(() => EItemAttributeDisplayType.Compact),
        });

        instance.SafelyAddQualityToList(new ItemAttribute(EItemAttributeId.MalfMisfireChance.ToGame())
        {
            Name = EItemAttributeId.MalfMisfireChance.GetName(),
            Base = (Func<float>)(() => instance.MalfMisfireChance),
            StringValue = (Func<string>)(() =>
            {
                float maxMalfMisfireChance = AmmoTemplate.MaxMalfMisfireChance;
                int index = instance.MalfMisfireChance <= 0f ? 0
                    : instance.MalfMisfireChance < 3f * maxMalfMisfireChance / 7f ? 1
                    : instance.MalfMisfireChance < 4f * maxMalfMisfireChance / 7f ? 2
                    : instance.MalfMisfireChance < 5f * maxMalfMisfireChance / 7f ? 3
                    : instance.MalfMisfireChance < 6f * maxMalfMisfireChance / 7f ? 4
                    : 5;
                return AmmoTemplate.MalfChancesKeys[index].Localized();
            }),
            DisplayType = (Func<EItemAttributeDisplayType>)(() => EItemAttributeDisplayType.Compact),
        });

        instance.SafelyAddQualityToList(new ItemAttribute(EItemAttributeId.MalfFeedChance.ToGame())
        {
            Name = EItemAttributeId.MalfFeedChance.GetName(),
            Base = (Func<float>)(() => instance.MalfFeedChance),
            StringValue = (Func<string>)(() =>
            {
                float maxMalfFeedChance = AmmoTemplate.MaxMalfFeedChance;
                int index = instance.MalfFeedChance <= 0f ? 0
                    : instance.MalfFeedChance < 1f * maxMalfFeedChance / 7f ? 1
                    : instance.MalfFeedChance < 3f * maxMalfFeedChance / 7f ? 2
                    : instance.MalfFeedChance < 5f * maxMalfFeedChance / 7f ? 3
                    : instance.MalfFeedChance < 6f * maxMalfFeedChance / 7f ? 4
                    : 5;
                return AmmoTemplate.MalfChancesKeys[index].Localized();
            }),
            DisplayType = (Func<EItemAttributeDisplayType>)(() => EItemAttributeDisplayType.Compact),
        });
    }

    public static int GetPenetrationArmorClass(this AmmoTemplate instance)
    {
        var armorClasses = Singleton<GlobalConfiguration>.Instance.Armor.ArmorClass;
        for (int i = armorClasses.Length - 1; i >= 0; i--)
            if (armorClasses[i].Resistance <= instance.PenetrationPower)
                return i;
        return 0;
    }
}
