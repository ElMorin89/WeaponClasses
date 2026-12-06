using ModsPlus;

namespace WeaponClasses.Cards
{
    public abstract class WeaponProfileCard : SimpleCard
    {
        internal abstract WeaponStats BaseStats { get; }

        protected sealed override void Added(Player player, Gun gun, GunAmmo gunAmmo, CharacterData data, HealthHandler health, Gravity gravity, Block block, CharacterStatModifiers characterStats)
        {
            WeaponProfile.SetBase(player, BaseStats);
        }
    }

    public abstract class WeaponModifierCard : SimpleCard
    {
        internal abstract void ModifyWeapon(ref WeaponStats weapon);
    }
}
