using System;
using Il2Cpp;
using Il2CppSystem.Collections.Generic;
using Il2CppTLD.Gear;
using SelectingBad;
using static SelectingBad.RadialGearRules;

internal static class RadialGearTests
{
    private static readonly PlayerManager Player = new();
    private static int passed;

    private static void Check(string name, bool ok)
    {
        if (!ok)
            throw new InvalidOperationException(name);
        passed++;
    }

    private static void Verify(string name, GearItem selected, GearItem held, int count, GearItem target,
        params GearItem[] others)
    {
        var items = new List<GearItem> { selected };
        items.AddRange(others);
        var kind = GetKind(selected);
        Check(name + " enabled", IsEnabled(kind));
        Check(name + " count", CountUsable(selected, held, Player, items, kind) == count);
        Check(name + " target", FindTarget(selected, held, Player, items, kind) == target);
    }

    private static GearItem Gun(GunType type, string model, float condition) => new()
    {
        GearItemData = model, CurrentHP = condition, m_GunItem = new GunItem { m_GunType = type }
    };

    private static GearItem Flare(string color) => new()
    {
        GearItemData = "Flare", m_FlareItem = new FlareItem { m_Type = color }
    };

    private static GearItem Matches(MatchesType type, int units) => new()
    {
        GearItemData = type.ToString(),
        m_MatchesItem = new MatchesItem { m_MatchesType = type },
        m_StackableItem = new StackableItem { m_Units = units }
    };

    private static void CheckMatches(MatchesType type, MatchesType otherType)
    {
        var pack = Matches(type, 3);
        var other = Matches(otherType, 12);
        var spare = Matches(type, 2);
        var ruined = Matches(type, 5);
        ruined.Ruined = true;
        var kind = GetKind(pack);
        Verify(type + " untouched pack", pack, null, 3, pack, other);
        Verify(type + " separate stacks", pack, null, 5, pack, spare, ruined, other);
        pack.m_MatchesItem.Fresh = true;
        Verify(type + " held pack", pack, pack, 3, pack, other);
        pack.m_StackableItem.m_Units = 1;
        Verify(type + " last in hand", pack, pack, 1, null, other, ruined);
        Check(type + " dim icon", CanShowHeldIcon(pack, pack, Player, kind));
        Verify(type + " other type available", other, pack, 12, other, pack);
        pack.m_MatchesItem.Fresh = false;
        pack.m_MatchesItem.Burning = true;
        pack.m_StackableItem = null;
        Verify(type + " burning with split stack", pack, pack, 3, spare, other, spare);
        Verify(type + " spare selected", spare, pack, 3, spare, pack, ruined);
        Verify(type + " last burning", pack, pack, 1, null, other);
        Verify(type + " burning out of hand", spare, null, 2, spare, pack);
        pack.m_MatchesItem.m_DestroyNextFrame = true;
        Verify(type + " pending removal", pack, pack, 2, spare, spare);
        pack.m_MatchesItem.m_DestroyNextFrame = false;
        pack.m_MatchesItem.Burning = false;
        Verify(type + " spent", pack, null, 0, null);
        spare.m_StackableItem.m_Units = 0;
        Verify(type + " empty pack", spare, null, 0, null);
        Check(type + " native selection", !PrefersLowestCondition(kind) && !UsesDirectSwitch(kind));
    }

    private static GearItem Flashlight(string model, float charge) => new()
    {
        GearItemData = model, m_FlashlightItem = new FlashlightItem { m_CurrentBatteryCharge = charge }
    };

    private static void CheckFlashlights()
    {
        var standard = Flashlight("Flashlight", 1);
        var longLasting = Flashlight("Flashlight_LongLasting", 1);
        var spare = Flashlight("Flashlight", .3f);
        spare.CurrentHP = 17;
        var drained = Flashlight("Flashlight", 0);
        var broken = Flashlight("Flashlight", 1);
        broken.CurrentHP = 0;
        Verify("flashlight model", standard, null, 2, standard, spare, longLasting, drained, broken);
        Verify("flashlight spare", standard, standard, 2, spare, spare, longLasting);
        Verify("flashlight last", standard, standard, 1, null, drained, broken, longLasting);
        Verify("long-lasting last", longLasting, longLasting, 1, null, standard);
        Verify("drained flashlight", drained, null, 1, standard, standard);
        Verify("no charged flashlights", drained, null, 0, null, broken);
        drained.m_FlashlightItem.Lit = true;
        Verify("lit flashlight", drained, drained, 1, null);
        spare.Equippable = false;
        Verify("blocked spare", standard, standard, 1, null, spare);
        Check("native flashlight selection", !UsesDirectSwitch(GetKind(standard)) && !PrefersLowestCondition(GetKind(standard)));
    }

    private static void Main()
    {
        CheckMatches(MatchesType.WoodMatches, MatchesType.CardboardMatches);
        CheckMatches(MatchesType.CardboardMatches, MatchesType.WoodMatches);
        CheckFlashlights();

        foreach (var type in new[] { GunType.Rifle, GunType.Revolver, GunType.FlareGun, GunType.Shotgun })
        {
            var inHand = Gun(type, "A", 15);
            var newer = Gun(type, "A", 90);
            var older = Gun(type, "A", 25);
            var variant = Gun(type, "B", 10);
            var ruined = Gun(type, "A", 0);
            Verify(type + " single", inHand, null, 1, inHand);
            Verify(type + " last in hand", inHand, inHand, 1, null, variant, ruined);
            Verify(type + " spare", inHand, inHand, 2, older, ruined, variant, older);
            Verify(type + " priority", newer, inHand, 3, older, inHand, variant, older, ruined);
            Verify(type + " no item held", newer, null, 3, inHand, older, variant, inHand, ruined);
            Verify(type + " current selection held", inHand, inHand, 3, older, newer, older);
            var equal = Gun(type, "A", 25);
            Verify(type + " tie keeps original", older, null, 2, older, equal);
            Check(type + " switch behavior", UsesDirectSwitch(GetKind(newer)) == (type == GunType.Rifle));
            Verify(type + " different model held", older, variant, 1, older, variant);
            older.Equippable = false;
            Verify(type + " blocked spare", inHand, inHand, 1, null, older);
            Verify(type + " blocked lowest", newer, inHand, 2, newer, inHand, older, ruined);
        }
        Check("camera excluded", !IsEnabled(GetKind(Gun(GunType.Camera, "Camera", 100))));
        SelectionOptions.FirearmEnabled = false;
        Check("rifle disabled", !IsEnabled(GetKind(Gun(GunType.Rifle, "A", 80))));
        Check("revolver disabled", !IsEnabled(GetKind(Gun(GunType.Revolver, "B", 80))));
        foreach (var kind in new[] { RadialGearKind.Matches, RadialGearKind.Flashlight,
            RadialGearKind.Stone, RadialGearKind.Flare, RadialGearKind.NoiseMaker })
        {
            Check(kind + " automatic display", IsEnabled(kind));
            Check(kind + " unchanged selection order", !PrefersLowestCondition(kind));
        }
        SelectionOptions.FirearmEnabled = true;

        var stone = new GearItem { GearItemData = "Stone", m_StoneItem = new StoneItem() };
        var second = new GearItem { GearItemData = "Stone", m_StoneItem = new StoneItem() };
        Verify("last stone", stone, stone, 1, null);
        Verify("spare stone", stone, stone, 2, second, second);
        second.m_StoneItem.Thrown = true;
        stone.m_StackableItem = new StackableItem { m_Units = 3 };
        Verify("stack and thrown stone", stone, stone, 3, stone, second);
        stone.m_StackableItem.m_Units = 1;
        Verify("last stacked stone", stone, stone, 1, null, second);

        var red = Flare("Red");
        var blue = Flare("Blue");
        var spare = Flare("Red");
        Verify("flare colors", red, red, 1, null, blue);
        red.m_FlareItem.Fresh = false;
        red.m_FlareItem.Burning = true;
        Verify("burning in hand", red, red, 2, spare, blue, spare);
        spare.m_FlareItem.Fresh = false;
        Verify("spent or wet spare", red, red, 1, null, spare);
        spare.m_FlareItem.Fresh = true;
        spare.m_FlareItem.m_Thrown = true;
        Verify("thrown flare", red, red, 1, null, spare);

        var noise = new GearItem { GearItemData = "NoiseMaker", m_NoiseMakerItem = new NoiseMakerItem() };
        var backup = new GearItem { GearItemData = "NoiseMaker", m_NoiseMakerItem = new NoiseMakerItem() };
        backup.CurrentHP = 35;
        Verify("noise maker in pack", noise, null, 1, noise);
        Verify("preserve selected noise maker", noise, null, 2, noise, backup);
        Verify("last unlit noise maker in hand", noise, noise, 1, null);
        Check("unlit noise maker icon", CanShowHeldIcon(noise, noise, Player, GetKind(noise)));
        Verify("unlit noise maker with spare", noise, noise, 2, backup, backup);
        Check("unlit noise maker unlocked", !IsSwitchBlocked(GetKind(noise), noise));
        Check("no condition sorting for noise makers", !PrefersLowestCondition(GetKind(noise)));
        noise.m_NoiseMakerItem.Fresh = false;
        noise.m_NoiseMakerItem.WickLit = true;
        noise.Equippable = false;
        Verify("last lit noise maker in hand", noise, noise, 1, null);
        Check("lit noise maker icon", CanShowHeldIcon(noise, noise, Player, GetKind(noise)));
        Check("lit noise maker blocks input", IsSwitchBlocked(GetKind(noise), noise));
        Verify("lit noise maker locks spare", noise, noise, 2, null, backup);
        Verify("lit noise maker locks native spare selection", backup, noise, 2, null, noise);
        var extra = new GearItem { GearItemData = "NoiseMaker", m_NoiseMakerItem = new NoiseMakerItem() };
        var wet = new GearItem { GearItemData = "NoiseMaker", m_NoiseMakerItem = new NoiseMakerItem { Fresh = false } };
        Verify("locked total includes usable spares only", extra, noise, 3, null, noise, backup, wet);
        var rifle = Gun(GunType.Rifle, "Rifle", 80);
        Verify("other slots unaffected by lit fuse", rifle, noise, 1, rifle, noise);
        Verify("reopen after detonation", extra, null, 2, extra, backup, wet);
        Verify("lit noise maker cannot be a spare", backup, backup, 1, null, noise);
        noise.m_NoiseMakerItem.m_Thrown = true;
        Check("released noise maker unlocked", !IsSwitchBlocked(GetKind(noise), noise));
        Verify("released before inventory removal", noise, noise, 1, backup, backup);
        Verify("thrown noise maker", noise, null, 0, null);
        Check("no stale icon on release", !CanShowHeldIcon(noise, noise, Player, GetKind(noise)));
        Verify("last spare after throw", backup, null, 1, backup, noise);
        backup.m_NoiseMakerItem.Fresh = false;
        Verify("spent or wet noise maker", backup, null, 0, null);
        Check("native noise maker handling", !UsesDirectSwitch(GetKind(noise)));

        var bow = new GearItem { GearItemData = "Bow", m_BowItem = new Component() };
        var worn = new GearItem { GearItemData = "Bow", m_BowItem = new Component(), CurrentHP = 12 };
        Verify("bow priority", bow, null, 2, worn, worn);
        worn.Ruined = true;
        Verify("ruined bow", bow, bow, 1, null, worn);
        var lamp = new GearItem { GearItemData = "Lamp", m_KeroseneLampItem = new KeroseneLampItem { m_CurrentFuelLiters = 1, Transition = true } };
        var empty = new GearItem { GearItemData = "Lamp", m_KeroseneLampItem = new KeroseneLampItem() };
        Verify("igniting lamp and empty spare", lamp, lamp, 1, null, empty);
        empty.m_KeroseneLampItem.m_CurrentFuelLiters = 2;
        Verify("igniting lamp and fueled spare", lamp, lamp, 2, empty, empty);
        Check("lamp locked", IsSwitchBlocked(GetKind(lamp), lamp));
        var torch = new GearItem { GearItemData = "Torch", m_TorchItem = new TorchItem { Burning = true } };
        Verify("burning torch", torch, torch, 1, null);
        Console.WriteLine($"{passed} radial gear checks passed.");
    }
}
