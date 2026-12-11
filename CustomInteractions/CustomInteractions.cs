using Comfort.Common;
using EFT.InventoryLogic;
using EFT.UI;
using Il2CppInterop.Runtime;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

using EmptyInteractions = EFT.UI.ContextInteractions<EFT.UI.BaseEmptyContextInteractions.EEmptyEnum>;

namespace IcyClawz.CustomInteractions;

public interface ICustomInteractionsProvider
{
    IEnumerable<CustomInteraction> GetCustomInteractions(ItemUiContext context, EItemViewType viewType, Item item);
}

public static class CustomInteractionsManager
{
    internal static readonly LinkedList<ICustomInteractionsProvider> Providers = [];

    public static void Register(ICustomInteractionsProvider provider)
    {
        if (!Providers.Contains(provider))
            Providers.AddLast(provider);
    }
}

public class CustomInteraction(ItemUiContext context)
{
    internal readonly CustomInteractionImpl Impl = new(context);

    public Func<string> Caption { get => Impl.Caption; set => Impl.Caption = value; }
    public Func<Sprite> Icon { get => Impl.Icon; set => Impl.Icon = value; }
    public Action Action { get => Impl.Action; set => Impl.Action = value; }
    public Func<IEnumerable<CustomInteraction>> SubMenu { get => Impl.SubMenu; set => Impl.SubMenu = value; }
    public Func<bool> Enabled { get => Impl.Enabled; set => Impl.Enabled = value; }
    public Func<string> Error { get => Impl.Error; set => Impl.Error = value; }
}

// 게임 쪽 메뉴 항목에는 열쇠만 넣고, 나머지(글자·동작·하위 메뉴)는 여기 C# 쪽에 둔다
internal sealed class CustomInteractionImpl(ItemUiContext context)
{
    private const int MaxLive = 512;
    private static readonly Dictionary<string, CustomInteractionImpl> Live = [];
    private static readonly Queue<string> Order = [];
    private static long _next;

    internal readonly ItemUiContext Context = context;
    internal readonly string Key = $"IcyClawz.CustomInteractions.{_next++}";

    public Func<string> Caption { get; set; }
    public Func<Sprite> Icon { get; set; }
    public Action Action { get; set; }
    public Func<IEnumerable<CustomInteraction>> SubMenu { get; set; }
    public Func<bool> Enabled { get; set; }
    public Func<string> Error { get; set; }

    public bool IsInteractive() => Enabled?.Invoke() ?? true;

    internal static bool TryGet(string key, out CustomInteractionImpl impl)
    {
        impl = null;
        return key != null && Live.TryGetValue(key, out impl);
    }

    internal DynamicContextInteraction ToGame()
    {
        if (Live.TryAdd(Key, this))
        {
            Order.Enqueue(Key);
            if (Order.Count > MaxLive)
                Live.Remove(Order.Dequeue());
        }
        return new DynamicContextInteraction(Key, Key, null, null, null, null);
    }
}

internal static class InteractionButtonsContainerExtensions
{
    public static void AddCustomButton(this InteractionButtonsContainer instance, CustomInteractionImpl impl)
    {
        bool isInteractive = impl.IsInteractive();
        List<CustomInteraction> subMenu = impl.SubMenu?.Invoke()?.ToList();
        SimpleContextMenuButton button = null;
        button = instance.CreateContextButton(
            impl.Key,
            impl.Caption?.Invoke() ?? "",
            instance._buttonTemplate,
            instance._buttonsContainer,
            impl.Icon?.Invoke(),
            (Action)(() =>
            {
                if (isInteractive)
                    impl.Action?.Invoke();
            }),
            (Action)(() =>
            {
                instance._subMenuButton = button;
                instance.CloseSubMenu();
                if (isInteractive && subMenu is { Count: > 0 })
                {
                    EmptyInteractions subInteractions = CreateEmptyInteractions(impl.Context);
                    foreach (CustomInteraction sub in subMenu)
                        subInteractions._dynamicInteractions[sub.Impl.Key] = sub.Impl.ToGame();
                    instance.SetSubInteractions(subInteractions);
                }
            }),
            subMenu is { Count: > 0 },
            false
        );
        button.SetButtonInteraction(
            isInteractive ? SuccessfulResult.New : new FailedResult(impl.Error?.Invoke() ?? "", 0)
        );
        instance.BindButton(button);
    }

    // 항목이 하나도 없는 메뉴 자료. 부모 클래스는 추상이라 만들 수 없어서, 아이콘 없는 빈 메뉴로 쓸 수 있는 채팅 메뉴 객체를
    // 만들되 채팅 쪽 생성자(서버 목록 요청) 대신 부모 생성자만 부른다
    private static unsafe EmptyInteractions CreateEmptyInteractions(ItemUiContext context)
    {
        IntPtr instance = IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ChatContextInteractions>.NativeClassPtr);
        IntPtr constructor = IL2CPP.il2cpp_class_get_method_from_name(Il2CppClassPointerStore<BaseEmptyContextInteractions>.NativeClassPtr, ".ctor", 1);
        IntPtr argument = IL2CPP.Il2CppObjectBaseToPtr(context);
        var result = new EmptyInteractions(instance);
        IntPtr exception = IntPtr.Zero;
        IL2CPP.il2cpp_runtime_invoke(constructor, instance, (void**)&argument, ref exception);
        Il2CppException.RaiseExceptionIfNecessary(exception);
        return result;
    }
}
