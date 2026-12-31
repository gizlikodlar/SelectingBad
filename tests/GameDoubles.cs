// Stand-ins for the game API used by RadialGearRules. Never included by Build.ps1.
namespace Il2CppSystem.Collections.Generic
{
    public class List<T> : System.Collections.Generic.List<T> { }
}

namespace Il2CppTLD.IntBackedUnit
{
    public static class ItemLiquidVolume { public const int Zero = 0; }
}

namespace Il2CppTLD.Gear
{
    public sealed class KeroseneLampItem : Il2Cpp.Component
    {
        public int m_CurrentFuelLiters;
        public bool Transition;
        public bool IsIgnitingOrExtinguishing() => Transition;
        public bool IsPaused() => false;
    }
}

namespace Il2Cpp
{
    public class Component
    {
        public static implicit operator bool(Component instance) => instance != null;
    }

    public sealed class PlayerManager
    {
        public bool ItemCanEquipInHands(GearItem item) => item.Equippable;
    }

    public sealed class GearItem : Component
    {
        public string GearItemData;
        public float CurrentHP = 100;
        public bool Equippable = true;
        public bool Ruined;
        public Component m_BowItem;
        public Il2CppTLD.Gear.KeroseneLampItem m_KeroseneLampItem;
        public FlashlightItem m_FlashlightItem;
        public MatchesItem m_MatchesItem;
        public TorchItem m_TorchItem;
        public FlareItem m_FlareItem;
        public NoiseMakerItem m_NoiseMakerItem;
        public GunItem m_GunItem;
        public StoneItem m_StoneItem;
        public StackableItem m_StackableItem;
        public float GetNormalizedCondition() => CurrentHP / 100;
        public bool IsWornOut() => Ruined;
        public bool IsUnequipInProgress() => false;
    }

    public enum GunType { Revolver, Rifle, FlareGun, Camera, Shotgun }
    public sealed class GunItem : Component { public GunType m_GunType; }
    public sealed class StackableItem : Component { public int m_Units; }
    public sealed class FlashlightItem : Component
    {
        public float m_CurrentBatteryCharge;
        public bool Lit;
        public bool IsLit() => Lit;
    }

    public enum MatchesType { WoodMatches, CardboardMatches }
    public sealed class MatchesItem : Component
    {
        public MatchesType m_MatchesType;
        public bool m_DestroyNextFrame;
        public bool Burning;
        public bool Fresh;
        public bool IsBurning() => Burning;
        public bool IsFresh() => Fresh;
    }

    public sealed class StoneItem : Component
    {
        public bool Thrown;
        public bool IsThrown() => Thrown;
    }

    public sealed class FlareItem : Component
    {
        public string m_Type;
        public bool m_Thrown;
        public bool Fresh = true;
        public bool Burning;
        public bool IsFresh() => Fresh;
        public bool IsBurning() => Burning;
    }

    public sealed class NoiseMakerItem : Component
    {
        public bool m_Thrown;
        public bool Fresh = true;
        public bool WickLit;
        public bool IsFresh() => Fresh;
        public bool IsWickLit() => WickLit;
    }

    public sealed class TorchItem : Component
    {
        public bool Burning;
        public bool IsPaused() => false;
        public bool IsSetToIgniteAfterDelay() => false;
        public bool IsExtinguishing() => false;
        public bool IsBurnedOut() => false;
        public bool CanBeLit() => !Burning;
    }
}
