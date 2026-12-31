using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using HarmonyLib;
using Il2Cpp;
using Il2CppSystem.Collections.Generic;
using Il2CppTLD.Gear;
using MelonLoader;
using UnityEngine;
using static SelectingBad.RadialGearRules;

[assembly: AssemblyVersion("1.1.1.0")]
[assembly: AssemblyFileVersion("1.1.1.0")]
[assembly: AssemblyInformationalVersion("1.1.1")]
[assembly: MelonInfo(typeof(SelectingBad.SelectingBadMod), "Selecting Bad", "1.1.1", "gizlikodlar")]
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
            if (__result == null || __result.Count == 0)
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

                // Keep torch and lantern replacements visible during temporary transitions.
                bool holdingSameType = kind == heldKind;
                if (kind == RadialGearKind.Torch && !holdingSameType
                    && (selected.m_TorchItem.IsBurning() || HasFlameTransition(selected.m_TorchItem)))
                    continue;

                matches ??= new List<GearItem>();
                inventory.GetItems(Utils.SanitizePrefabName(selected.name), matches);

                var best = FindTarget(selected, heldItem, player, matches, kind);
                // Keep the game's original fallback for an unequipped bow or torch.
                if (!best && !holdingSameType && kind is RadialGearKind.Bow or RadialGearKind.Torch)
                    continue;

                // A null entry keeps the native slot position and disables its radial arm.
                if (!best && CanShowHeldIcon(heldItem, selected, player, kind))
                {
                    // Only a lit noise maker can disable a slot that still has usable spares.
                    int count = kind == RadialGearKind.NoiseMaker
                        ? CountUsable(selected, heldItem, player, matches, kind) : 1;
                    HeldGearIcon.Remember(slot, heldItem, count);
                }

                if (best != selected)
                    __result[slot] = best;
            }
        }
    }

    [HarmonyPatch]
    internal static class HeldGearIcon
    {
        // These menus build their own arms. Keep the native slot only for the current build.
        private static (int Slot, GearItem Item, int Count) pending;

        private static System.Collections.Generic.IEnumerable<MethodBase> TargetMethods()
        {
            yield return AccessTools.Method(typeof(Panel_ActionsRadial), nameof(Panel_ActionsRadial.ShowLightSourceRadial));
            yield return AccessTools.Method(typeof(Panel_ActionsRadial), nameof(Panel_ActionsRadial.ShowWeaponRadial));
        }

        private static void Prefix() => pending = default;

        internal static void Remember(int slot, GearItem item, int count) => pending = (slot, item, count);

        private static void Postfix(Panel_ActionsRadial __instance)
        {
            var (slot, item, count) = pending;
            pending = default;
            if (!item)
                return;

            var arms = __instance.m_RadialArms;
            if (arms == null || slot >= arms.Length)
                return;

            var arm = arms[slot];
            if (!arm || arm.m_RadialArmEnabled || !arm.IsEmpty() || !arm.m_Texture)
                return;

            var icon = item.GetInventoryIconTexture();
            if (!icon)
                return;

            // The texture overload leaves the disabled arm without gear or a click callback.
            arm.OverrideSpriteWithGearIcon(icon, true, string.Empty);
            RadialGearCount.SetLabel(arm, count);
            Utils.SetActive(arm.m_Texture.gameObject, true);
        }
    }

    [HarmonyPatch(typeof(Panel_ActionsRadial), nameof(Panel_ActionsRadial.UseItem))]
    internal static class RadialGearSwitch
    {
        private static bool Prefix(Panel_ActionsRadial __instance, GearItem __0, out GearItem __state)
        {
            __state = null;
            var kind = GetKind(__0);
            if (!IsEnabled(kind))
                return true;

            var player = GameManager.GetPlayerManagerComponent();
            if (!player)
                return true;

            var held = player.m_ItemInHands;
            if (!UsesDirectSwitch(kind))
                return !IsSwitchBlocked(kind, held);

            bool switching = held && kind == GetKind(held)
                && (kind != RadialGearKind.Rifle || SameModel(held, __0));
            bool requireReady = kind == RadialGearKind.Lantern || (switching && kind == RadialGearKind.Rifle);
            if (!switching && !requireReady)
                return true;

            if (!__0.m_InPlayerInventory || !CanSelect(__0, held, player, kind) || IsSwitchBlocked(kind, held))
                return false;
            if (requireReady && (player.m_QueuedEquipItem || !player.IsReadyToEquip()))
                return false;

            if (!switching)
                return true;

            bool droppingLitTorch = kind == RadialGearKind.Torch && held.m_TorchItem.IsBurning();
            if (held.IsUnequipInProgress() || player.m_QueuedEquipItem)
                return !droppingLitTorch;

            if (!droppingLitTorch)
            {
                if (!player.CanHolsterItemInHand())
                    return !requireReady;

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

    // Placement bypasses UseItem. Keep the same transition lock for the secondary action.
    [HarmonyPatch(typeof(RadialMenuArm), nameof(RadialMenuArm.DoAltClickAction))]
    internal static class RadialGearPlacement
    {
        private static bool Prefix(RadialMenuArm __instance)
        {
            var kind = GetKind(__instance.GetGearItem());
            if (!IsEnabled(kind))
                return true;

            var player = GameManager.GetPlayerManagerComponent();
            return !player || !IsSwitchBlocked(kind, player.m_ItemInHands);
        }
    }

    [HarmonyPatch(typeof(RadialMenuArm), nameof(RadialMenuArm.UpdateStackLabel))]
    internal static class RadialGearCount
    {
        private static void Postfix(RadialMenuArm __instance)
        {
            var item = __instance.GetGearItem();
            var kind = GetKind(item);
            if (!IsEnabled(kind))
                return;

            var inventory = GameManager.GetInventoryComponent();
            var player = GameManager.GetPlayerManagerComponent();
            if (!inventory || !player)
                return;

            var held = player.m_ItemInHands;
            var matches = new List<GearItem>();
            inventory.GetItems(Utils.SanitizePrefabName(item.name), matches);
            SetLabel(__instance, CountUsable(item, held, player, matches, kind));
        }

        internal static void SetLabel(RadialMenuArm arm, int count) =>
            arm.m_StackLabel.text = count > 1 ? count.ToString() : string.Empty;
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
            if (!held || !held.m_TorchItem || held == item || HasFlameTransition(held.m_TorchItem))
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
