using Il2Cpp;
using Il2CppSystem.Collections.Generic;
using Il2CppTLD.Gear;
using Il2CppTLD.IntBackedUnit;

namespace SelectingBad
{
    internal static class SelectionOptions
    {
        internal static bool BowEnabled { get; set; } = true;
        internal static bool TorchEnabled { get; set; } = true;
        internal static bool ArrowLowestCondition { get; set; } = true;
        internal static bool LanternEnabled { get; set; } = true;
        internal static bool FirearmEnabled { get; set; } = true;
    }

    internal enum RadialGearKind
    {
        None,
        Bow,
        Torch,
        Lantern,
        Flashlight,
        Matches,
        Stone,
        Flare,
        NoiseMaker,
        Rifle,
        OtherFirearm
    }

    internal static class RadialGearRules
    {
        internal static RadialGearKind GetKind(GearItem item)
        {
            if (!item)
                return RadialGearKind.None;
            if (item.m_TorchItem)
                return RadialGearKind.Torch;
            if (item.m_BowItem)
                return RadialGearKind.Bow;
            if (item.m_KeroseneLampItem)
                return RadialGearKind.Lantern;
            if (item.m_FlashlightItem)
                return RadialGearKind.Flashlight;
            if (item.m_MatchesItem)
                return RadialGearKind.Matches;
            if (item.m_StoneItem)
                return RadialGearKind.Stone;
            if (item.m_FlareItem)
                return RadialGearKind.Flare;
            if (item.m_NoiseMakerItem)
                return RadialGearKind.NoiseMaker;

            var gun = item.m_GunItem;
            if (!gun)
                return RadialGearKind.None;
            // Cameras also have a GunItem component.
            return gun.m_GunType switch
            {
                GunType.Rifle => RadialGearKind.Rifle,
                GunType.Revolver or GunType.FlareGun or GunType.Shotgun => RadialGearKind.OtherFirearm,
                _ => RadialGearKind.None
            };
        }

        internal static bool IsEnabled(RadialGearKind kind) => kind switch
        {
            RadialGearKind.Bow => SelectionOptions.BowEnabled,
            RadialGearKind.Torch => SelectionOptions.TorchEnabled,
            RadialGearKind.Lantern => SelectionOptions.LanternEnabled,
            RadialGearKind.Flashlight or RadialGearKind.Matches or RadialGearKind.Stone
                or RadialGearKind.Flare or RadialGearKind.NoiseMaker => true,
            RadialGearKind.Rifle or RadialGearKind.OtherFirearm => SelectionOptions.FirearmEnabled,
            _ => false
        };

        internal static bool PrefersLowestCondition(RadialGearKind kind) =>
            kind is RadialGearKind.Bow or RadialGearKind.Torch or RadialGearKind.Lantern
                or RadialGearKind.Rifle or RadialGearKind.OtherFirearm;

        // Target priority is independent of whether a click also equips the replacement.
        internal static bool UsesDirectSwitch(RadialGearKind kind) =>
            kind is RadialGearKind.Bow or RadialGearKind.Torch or RadialGearKind.Lantern or RadialGearKind.Rifle;

        internal static bool SameModel(GearItem item, GearItem model) =>
            item && model && item.GearItemData == model.GearItemData
            && (!model.m_FlareItem || (item.m_FlareItem && item.m_FlareItem.m_Type == model.m_FlareItem.m_Type))
            && (!model.m_MatchesItem || (item.m_MatchesItem && item.m_MatchesItem.m_MatchesType == model.m_MatchesItem.m_MatchesType));

        internal static GearItem FindTarget(GearItem selected, GearItem held, PlayerManager player,
            List<GearItem> matches, RadialGearKind kind)
        {
            // Keep the slot disabled for this opening, even if the fuse expires with the wheel up.
            if (kind == RadialGearKind.NoiseMaker && IsSwitchBlocked(kind, held))
                return null;

            bool preferLowest = PrefersLowestCondition(kind);
            var best = CanSelect(selected, held, player, kind) ? selected : null;
            if (best && !preferLowest)
                return best;

            float bestCondition = best ? best.GetNormalizedCondition() : float.PositiveInfinity;
            for (int i = 0; i < matches.Count; i++)
            {
                var candidate = matches[i];
                if (candidate == selected || !SameModel(candidate, selected) || !CanSelect(candidate, held, player, kind))
                    continue;
                if (!preferLowest)
                    return candidate;

                float condition = candidate.GetNormalizedCondition();
                if (condition < bestCondition)
                {
                    best = candidate;
                    bestCondition = condition;
                }
            }
            return best;
        }

        internal static int CountUsable(GearItem model, GearItem held, PlayerManager player,
            List<GearItem> matches, RadialGearKind kind)
        {
            int count = 0;
            for (int i = 0; i < matches.Count; i++)
            {
                var item = matches[i];
                if (SameModel(item, model))
                    count += UsableUnits(item, held, player, kind);
            }
            return count;
        }

        // One unit of a held stack counts towards the total but cannot be a replacement.
        internal static bool CanSelect(GearItem item, GearItem held, PlayerManager player, RadialGearKind kind) =>
            UsableUnits(item, held, player, kind) > (item == held ? 1 : 0);

        internal static bool CanShowHeldIcon(GearItem held, GearItem model, PlayerManager player, RadialGearKind kind) =>
            SameModel(held, model) && UsableUnits(held, held, player, kind) > 0;

        private static int UsableUnits(GearItem item, GearItem held, PlayerManager player, RadialGearKind kind)
        {
            if (!item || item.IsWornOut() || !(item.CurrentHP > 0f))
                return 0;

            bool inHand = item == held;
            if (!inHand && !player.ItemCanEquipInHands(item))
                return 0;

            switch (kind)
            {
                case RadialGearKind.Bow:
                    return item.m_BowItem ? 1 : 0;
                case RadialGearKind.Lantern:
                    var lamp = item.m_KeroseneLampItem;
                    return lamp && lamp.m_CurrentFuelLiters > ItemLiquidVolume.Zero && (inHand || !HasLampTransition(lamp)) ? 1 : 0;
                case RadialGearKind.Flashlight:
                    var flashlight = item.m_FlashlightItem;
                    // GetNormalizedCharge can report zero outside an aurora even with a full battery.
                    return flashlight && (flashlight.m_CurrentBatteryCharge > 0f || (inHand && flashlight.IsLit())) ? 1 : 0;
                case RadialGearKind.Matches:
                    var match = item.m_MatchesItem;
                    if (!match || match.m_DestroyNextFrame)
                        return 0;
                    // Ignition separates the burning match from the remaining stack.
                    // Untouched packs can report IsFresh() == false before being equipped.
                    if (match.IsBurning())
                        return inHand ? 1 : 0;
                    if (!item.m_StackableItem && !match.IsFresh())
                        return 0;
                    break;
                case RadialGearKind.Torch:
                    var torch = item.m_TorchItem;
                    // A burning torch is usable even though we cannot light it again.
                    return torch && (inHand ? !torch.IsBurnedOut() : torch.CanBeLit() && !HasFlameTransition(torch)) ? 1 : 0;
                case RadialGearKind.Rifle:
                case RadialGearKind.OtherFirearm:
                    // Count physical weapons, regardless of how many rounds are loaded.
                    return item.m_GunItem ? 1 : 0;
                case RadialGearKind.Stone:
                    if (!item.m_StoneItem || item.m_StoneItem.IsThrown())
                        return 0;
                    break;
                case RadialGearKind.NoiseMaker:
                    var noiseMaker = item.m_NoiseMakerItem;
                    if (!noiseMaker || noiseMaker.m_Thrown)
                        return 0;
                    if (inHand && noiseMaker.IsWickLit())
                        return 1;
                    if (!noiseMaker.IsFresh())
                        return 0;
                    break;
                case RadialGearKind.Flare:
                    var flare = item.m_FlareItem;
                    if (!flare || flare.m_Thrown)
                        return 0;
                    if (inHand && flare.IsBurning())
                        return 1;
                    if (!flare.IsFresh())
                        return 0;
                    break;
                default:
                    return 0;
            }

            var stack = item.m_StackableItem;
            return stack ? System.Math.Max(0, stack.m_Units) : 1;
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
                RadialGearKind.NoiseMaker => heldItem.m_NoiseMakerItem
                    && !heldItem.m_NoiseMakerItem.m_Thrown && heldItem.m_NoiseMakerItem.IsWickLit(),
                _ => false
            };
        }
    }
}
