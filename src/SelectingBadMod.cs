using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using HarmonyLib;
using Il2Cpp;
using Il2CppSystem.Collections.Generic;
using Il2CppTLD.Gear;
using Il2CppTLD.IntBackedUnit;
using MelonLoader;
using UnityEngine;

[assembly: AssemblyVersion("1.1.0.0")]
[assembly: AssemblyFileVersion("1.1.0.0")]
[assembly: AssemblyInformationalVersion("1.1.0")]
[assembly: MelonInfo(typeof(SelectingBad.SelectingBadMod), "Selecting Bad", "1.1.0", "gizlikodlar")]
[assembly: MelonGame("Hinterland", "TheLongDark")]
[assembly: MelonOptionalDependencies("ModSettings")]

namespace SelectingBad
{
    public sealed class SelectingBadMod : MelonMod
    {
        private Action drawSettings;

        public override void OnInitializeMelon()
        {
            foreach (var assembly in AppDomain.CurrentDomain.GetAssemblies())
            {
                if (assembly.GetName().Name != "ModSettings")
                    continue;

                try
                {
                    RegisterSettings();
                    LoggerInstance.Msg("Mod Settings editor registered.");
                }
                catch (Exception error) { LoggerInstance.Warning($"ModSettings registration failed: {error.Message}"); }
                break;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void RegisterSettings() => drawSettings = SelectingBadSettings.Register();

        public override void OnGUI() => drawSettings?.Invoke();
    }

    internal static class SelectionOptions
    {
        internal static bool BowEnabled { get; set; } = true;
        internal static bool TorchEnabled { get; set; } = true;
        internal static bool ArrowLowestCondition { get; set; } = true;
        internal static bool LanternEnabled { get; set; } = true;
    }

    internal enum RadialGearKind
    {
        None,
        Bow,
        Torch,
        Lantern
    }

    [HarmonyPatch(typeof(Inventory), nameof(Inventory.GetLowestConditionArrow))]
    internal static class ArrowSelection
    {
        private static void Postfix(Inventory __instance, GearItemData __0, ref GearItem __result)
        {
            if (SelectionOptions.ArrowLowestCondition || !__result)
                return;

            var items = __instance.m_Items;
            if (items == null)
                return;

            // The bow supplies the selected arrow type. Keep that type and reverse the condition preference.
            if (__result.IsWornOut() || !(__result.CurrentHP > 0f))
                __result = null;

            float bestCondition = __result ? __result.GetNormalizedCondition() : float.NegativeInfinity;
            for (int i = 0; i < items.Count; i++)
            {
                var candidate = items[i].m_GearItem;
                if (!candidate || candidate.GearItemData != __0 || !candidate.m_ArrowItem
                    || candidate.IsWornOut() || !(candidate.CurrentHP > 0f))
                    continue;

                float condition = candidate.GetNormalizedCondition();
                if (condition > bestCondition)
                {
                    __result = candidate;
                    bestCondition = condition;
                }
            }
        }
    }

    [HarmonyPatch(typeof(Panel_ActionsRadial), nameof(Panel_ActionsRadial.GetGearItemsForRadial))]
    internal static class RadialGearSelection
    {
        private static void Postfix(List<GearItem> __result)
        {
            if ((!SelectionOptions.BowEnabled && !SelectionOptions.TorchEnabled && !SelectionOptions.LanternEnabled)
                || __result == null || __result.Count == 0)
                return;

            var inventory = GameManager.GetInventoryComponent();
            var player = GameManager.GetPlayerManagerComponent();
            if (!inventory || !player)
                return;

            // The inventory's hidden flag can outlive holstering. Use the current item in hand.
            var heldItem = player.m_ItemInHands;
            var heldKind = GetKind(heldItem);
            List<GearItem> matches = null;
            for (int slot = 0; slot < __result.Count; slot++)
            {
                var selected = __result[slot];
                if (!selected)
                    continue;

                var kind = GetKind(selected);
                if (!IsEnabled(kind))
                    continue;

                bool holdingSameType = kind == heldKind;
                if (holdingSameType && IsSwitchBlocked(kind, heldItem))
                {
                    __result[slot] = null;
                    continue;
                }

                if (kind == RadialGearKind.Torch && !holdingSameType
                    && (selected.m_TorchItem.IsBurning() || HasFlameTransition(selected.m_TorchItem)))
                    continue;

                matches ??= new List<GearItem>();
                inventory.GetItems(Utils.SanitizePrefabName(selected.name), matches);

                bool selectedEligible = IsEligible(selected, heldItem, player, kind);
                // A null entry keeps the native slot position and disables its radial arm.
                var best = selectedEligible || (!holdingSameType && kind != RadialGearKind.Lantern) ? selected : null;
                float bestCondition = selectedEligible
                    ? selected.GetNormalizedCondition()
                    : float.PositiveInfinity;

                for (int i = 0; i < matches.Count; i++)
                {
                    var candidate = matches[i];
                    if (candidate == selected || !IsEligible(candidate, heldItem, player, kind))
                        continue;

                    float condition = candidate.GetNormalizedCondition();
                    if (condition < bestCondition)
                    {
                        best = candidate;
                        bestCondition = condition;
                    }
                }

                if (best != selected)
                    __result[slot] = best;
            }
        }

        internal static RadialGearKind GetKind(GearItem item)
        {
            if (!item)
                return RadialGearKind.None;
            if (item.m_TorchItem)
                return RadialGearKind.Torch;
            if (item.m_BowItem)
                return RadialGearKind.Bow;
            return item.m_KeroseneLampItem ? RadialGearKind.Lantern : RadialGearKind.None;
        }

        internal static bool IsEnabled(RadialGearKind kind) => kind switch
        {
            RadialGearKind.Bow => SelectionOptions.BowEnabled,
            RadialGearKind.Torch => SelectionOptions.TorchEnabled,
            RadialGearKind.Lantern => SelectionOptions.LanternEnabled,
            _ => false
        };

        internal static bool IsEligible(GearItem item, GearItem heldItem, PlayerManager player, RadialGearKind kind)
        {
            if (!item || item == heldItem || item.IsWornOut() || !(item.CurrentHP > 0f)
                || !player.ItemCanEquipInHands(item))
                return false;

            if (kind == RadialGearKind.Bow)
                return item.m_BowItem;

            if (kind == RadialGearKind.Lantern)
            {
                var lamp = item.m_KeroseneLampItem;
                return lamp && lamp.m_CurrentFuelLiters > ItemLiquidVolume.Zero && !HasLampTransition(lamp);
            }

            var torch = item.m_TorchItem;
            return torch && torch.CanBeLit() && !HasFlameTransition(torch);
        }

        internal static bool HasFlameTransition(TorchItem torch)
        {
            return torch && (torch.IsPaused() || torch.IsSetToIgniteAfterDelay() || torch.IsExtinguishing());
        }

        private static bool HasLampTransition(KeroseneLampItem lamp) =>
            lamp && (lamp.IsIgnitingOrExtinguishing() || lamp.IsPaused());

        internal static bool IsSwitchBlocked(RadialGearKind kind, GearItem heldItem)
        {
            if (!heldItem)
                return false;
            return kind switch
            {
                RadialGearKind.Torch => HasFlameTransition(heldItem.m_TorchItem),
                RadialGearKind.Lantern => heldItem.m_KeroseneLampItem
                    && (heldItem.IsUnequipInProgress() || HasLampTransition(heldItem.m_KeroseneLampItem)),
                _ => false
            };
        }
    }

    [HarmonyPatch(typeof(Panel_ActionsRadial), nameof(Panel_ActionsRadial.UseItem))]
    internal static class RadialGearSwitch
    {
        private static bool Prefix(Panel_ActionsRadial __instance, GearItem __0, out GearItem __state)
        {
            __state = null;
            var kind = RadialGearSelection.GetKind(__0);
            if (!RadialGearSelection.IsEnabled(kind))
                return true;

            var player = GameManager.GetPlayerManagerComponent();
            if (!player)
                return true;

            var held = player.m_ItemInHands;
            if (kind == RadialGearKind.Lantern
                && (!__0.m_InPlayerInventory || !RadialGearSelection.IsEligible(__0, held, player, kind)
                    || RadialGearSelection.IsSwitchBlocked(kind, held) || player.m_QueuedEquipItem
                    || !player.IsReadyToEquip()))
                return false;

            if (!held)
                return true;

            if (__0 == held)
                return false;

            if (kind != RadialGearSelection.GetKind(held))
                return true;

            if (kind != RadialGearKind.Lantern && (RadialGearSelection.IsSwitchBlocked(kind, held)
                || !__0.m_InPlayerInventory || !RadialGearSelection.IsEligible(__0, held, player, kind)))
                return false;

            bool droppingLitTorch = kind == RadialGearKind.Torch && held.m_TorchItem.IsBurning();
            if (held.IsUnequipInProgress() || player.m_QueuedEquipItem)
                return !droppingLitTorch;

            if (!droppingLitTorch)
            {
                if (!player.CanHolsterItemInHand())
                    return kind != RadialGearKind.Lantern;

                __state = held;
                return true;
            }

            // The same-model radial toggle holsters. EquipItem uses the game's lit-item drop path.
            player.EquipItem(__0, false);
            if (player.m_ItemInHands == __0 || player.m_QueuedEquipItem == __0)
                GameManager.MaybeBlockMoveInputUntilReleased(__instance);
            return false;
        }

        private static void Postfix(GearItem __0, GearItem __state)
        {
            if (!__state || !__0 || !__0.m_InPlayerInventory)
                return;

            var player = GameManager.GetPlayerManagerComponent();
            if (!player || player.m_QueuedEquipItem)
                return;

            var held = player.m_ItemInHands;
            if (held && (held != __state || !held.IsUnequipInProgress()))
                return;

            // Vanilla has started holstering the old instance. EquipItem can queue the clicked one
            // until that animation finishes and still applies the ordinary equip restrictions.
            player.EquipItem(__0, false);
        }
    }

    [HarmonyPatch(typeof(RadialMenuArm), nameof(RadialMenuArm.UpdateStackLabel))]
    internal static class RadialLightSourceCount
    {
        private static void Postfix(RadialMenuArm __instance)
        {
            var item = __instance.GetGearItem();
            var kind = RadialGearSelection.GetKind(item);
            if ((kind != RadialGearKind.Torch && kind != RadialGearKind.Lantern)
                || !RadialGearSelection.IsEnabled(kind))
                return;

            var inventory = GameManager.GetInventoryComponent();
            var player = GameManager.GetPlayerManagerComponent();
            if (!inventory || !player)
                return;

            var held = player.m_ItemInHands;
            int count = 0;
            if (!RadialGearSelection.IsSwitchBlocked(kind, held))
            {
                var matches = new List<GearItem>();
                inventory.GetItems(Utils.SanitizePrefabName(item.name), matches);
                for (int i = 0; i < matches.Count; i++)
                {
                    if (RadialGearSelection.IsEligible(matches[i], held, player, kind))
                        count++;
                }
            }

            __instance.m_StackLabel.text = count > 0 ? count.ToString() : string.Empty;
        }
    }

    [HarmonyPatch(typeof(Panel_ActionsRadial), nameof(Panel_ActionsRadial.UpdateDisplayText))]
    internal static class RadialTorchDisplay
    {
        private static void Postfix(Panel_ActionsRadial __instance)
        {
            if (!SelectionOptions.TorchEnabled)
                return;

            var arms = __instance.m_RadialArms;
            if (arms == null)
                return;

            for (int i = 0; i < arms.Length; i++)
            {
                var arm = arms[i];
                if (!arm || !arm.IsHoveredOver())
                    continue;

                var item = arm.GetGearItem();
                if (item && item.m_TorchItem)
                {
                    UpdateStackStatus(__instance, item.m_TorchItem, arm.m_StackLabel.text);
                    UpdateCondition(__instance, item);
                }
                return;
            }
        }

        private static void UpdateStackStatus(Panel_ActionsRadial panel, TorchItem torch, string count)
        {
            // Use the count already calculated for the arm. Hovering needs no inventory scan.
            var label = panel.m_StackStatusLabel;
            var icon = panel.m_StackStatusIcon;
            if (string.IsNullOrEmpty(count))
            {
                Utils.SetActive(label.gameObject, false);
                Utils.SetActive(icon.gameObject, false);
            }
            else if (!label.gameObject.activeSelf || label.text != count)
            {
                panel.UpdateAndEnableStackStatus(count, torch.m_RadialSpriteName, panel.m_StackStatusColor);
            }

            bool showIcon = icon.gameObject.activeSelf;
            Utils.SetActive(panel.m_GearConditionObject, showIcon);
            Utils.SetActive(panel.m_GearConditionCenteredObject, !showIcon);
        }

        private static void UpdateCondition(Panel_ActionsRadial panel, GearItem item)
        {
            var player = GameManager.GetPlayerManagerComponent();
            var held = player ? player.m_ItemInHands : null;
            if (!held || !held.m_TorchItem || held == item || RadialGearSelection.HasFlameTransition(held.m_TorchItem))
                return;

            // Vanilla renders the held torch's condition even when this arm targets another.
            int condition = item.GetRoundedCondition();
            Color color = condition < 50 ? item.GetColorBasedOnCondition() : Color.white;
            string label = $"{Utils.GetStringFromColor(color)}{condition}%";

            panel.m_GearConditionLabel.text = label;
            panel.m_GearConditionCenteredLabel.text = label;
            panel.m_GearConditionSprite.color = color;
            panel.m_GearConditionCenteredSprite.color = color;
        }
    }
}
