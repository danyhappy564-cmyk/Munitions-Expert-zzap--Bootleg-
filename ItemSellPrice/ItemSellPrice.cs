using Comfort.Common;
using EFT;
using EFT.InventoryLogic;
using EFT.Settings;
using EFT.Trading;
using Il2CppInterop.Runtime;
using SPTushonka.Reflection.Utils;
using System;
using System.Collections.Generic;
using System.Linq;

namespace IcyClawz.ItemSellPrice;

internal static class TraderClassExtensions
{
    public static async void UpdateSupplyData(this Trader trader)
    {
        try
        {
            if (trader._supplyData != null)
                return;
            Result<SupplyData> result = await ClientAppUtils.GetClientApp().GetClientBackEndSession().GetSupplyData(trader.Id).AsManaged();
            if (result.Succeed)
                trader._supplyData = result.Value;
            else
                Plugin.Logger.LogError("Failed to download supply data");
        }
        catch (Exception exception)
        {
            Plugin.Logger.LogError(exception);
        }
    }
}

internal static class ItemExtensions
{
    private const string MarkerName = "IcyClawz.SellPrice";

    private static readonly Dictionary<string, string[]> DisplayNames = new()
    {
        ["ch"] = ["售价（{0}）", "无法出售给商人"],
        ["cz"] = ["Prodejní cena ({0})", "Nemůže být prodán obchodníkům"],
        ["en"] = ["Selling price ({0})", "Cannot be sold to traders"],
        ["es"] = ["Precio de venta ({0})", "No puede ser vendido a los vendedores"],
        ["es-mx"] = ["Precio de venta ({0})", "No puede ser vendido a comerciantes"],
        ["fr"] = ["Prix de vente ({0})", "Ne peut pas être vendu aux marchands"],
        ["ge"] = ["Verkaufspreis ({0})", "Kann nicht an Händler verkauft werden"],
        ["hu"] = ["Eladási ár ({0})", "Kereskedőknek nem adható el"],
        ["it"] = ["Prezzo di vendita ({0})", "Non vendibile ai mercanti"],
        ["jp"] = ["販売価格（{0}）", "トレーダーには販売できません"],
        ["kr"] = ["판매 가격 ({0})", "상인에게 판매 불가"],
        ["pl"] = ["Cena sprzedaży ({0})", "Nie można sprzedawać handlarzom"],
        ["po"] = ["Preço de venda ({0})", "Não pode ser vendido a comerciantes"],
        ["ru"] = ["Цена продажи ({0})", "Невозможно продать торговцам"],
        ["sk"] = ["Predajná cena ({0})", "Nedá sa predať obchodníkom"],
        ["tu"] = ["Satış fiyatı ({0})", "Tüccarlara satılamaz"],
    };

    private static IEftSession Session => ClientAppUtils.GetClientApp().GetClientBackEndSession();

    public static void AddTraderOfferAttribute(this Item item)
    {
        var old = item.Attributes;
        if (old == null)
            return;
        for (int i = 0; i < old.Count; i++)
            if (old[i].Name == MarkerName)
                return;

        ItemAttribute attribute = new(Il2CppSystem.Enum.ToObject(Il2CppType.Of<EItemAttributeId>(), (int)EItemAttributeId.MoneySum).Cast<Il2CppSystem.Enum>())
        {
            Name = MarkerName,
            DisplayNameFunc = (Func<string>)(() =>
            {
                string language = Singleton<SettingsManager>.Instance?.Game?.Settings?.Language?.Value;
                if (language is null || !DisplayNames.ContainsKey(language))
                    language = "en";
                TraderOffer offer = GetBestTraderOffer(item);
                return offer is not null
                    ? string.Format(DisplayNames[language][0], offer.Name)
                    : DisplayNames[language][1];
            }),
            Base = (Func<float>)(() => GetBestTraderOffer(item)?.Price ?? 0.01f),
            StringValue = (Func<string>)(() =>
            {
                TraderOffer offer = GetBestTraderOffer(item);
                return offer is not null
                    ? $"{offer.Currency} {offer.Price}" + (offer.Count > 1 ? $" ({offer.Count})" : "")
                    : "";
            }),
            FullStringValue = (Func<string>)(() =>
                string.Join(Environment.NewLine, GetAllTraderOffers(item).Select(offer => $"{offer.Name}: {offer.Currency} {offer.Price}"))),
            DisplayType = (Func<EItemAttributeDisplayType>)(() => EItemAttributeDisplayType.Compact),
        };

        // 탄약은 같은 종류끼리 목록 하나를 같이 쓰므로, 고치지 않고 새 목록으로 바꿔 단다.
        // 무기는 첫 항목을 게임이 반동 갱신에 쓰므로 그 자리는 그대로 둔다
        var attributes = new Il2CppSystem.Collections.Generic.List<ItemAttribute>();
        int at = Il2.Is<Weapon>(item) && old.Count > 0 ? 1 : 0;
        for (int i = 0; i < old.Count; i++)
        {
            if (i == at)
                attributes.Add(attribute);
            attributes.Add(old[i]);
        }
        if (old.Count <= at)
            attributes.Add(attribute);
        item.Attributes = attributes;
    }

    private sealed record TraderOffer(string Name, int Price, string Currency, double Course, int Count);

    private static TraderOffer GetTraderOffer(Item item, Trader trader)
    {
        var courses = trader._supplyData?.CurrencyCourses;
        if (courses == null)
            return null;

        var price = trader.GetUserItemPrice(item);
        if (price == null || !price.HasValue)
            return null;

        var value = price.Value;
        MongoID currency = value.CurrencyId.Value;
        return new TraderOffer(
            trader.LocalizedName,
            value.Amount,
            CurrencyUtil.GetCurrencyCharById(currency),
            courses.TryGetValue(currency.ToString(), out double course) ? course : 1,
            item.StackObjectsCount
        );
    }

    private static List<TraderOffer> GetAllTraderOffers(Item item)
    {
        if (!Session.Profile.Examined(item))
            return [];
        if (item.Owner?.OwnerType is EOwnerType.RagFair or EOwnerType.Trader
            && (item.StackObjectsCount > 1 || item.UnlimitedCount))
        {
            item = item.CloneItem();
            item.StackObjectsCount = 1;
            item.UnlimitedCount = false;
        }
        return Session.Traders.ToManagedList()
            .Where(trader => !trader.Settings.AvailableInRaid)
            .Select(trader => GetTraderOffer(item, trader))
            .Where(offer => offer is not null)
            .OrderByDescending(offer => offer.Price * offer.Course)
            .ToList();
    }

    private static TraderOffer GetBestTraderOffer(Item item) =>
        GetAllTraderOffers(item).FirstOrDefault();
}
