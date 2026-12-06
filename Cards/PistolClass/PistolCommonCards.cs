using ClassesManagerReborn.Util;
using RarityLib.Utils;
using UnboundLib;

namespace WeaponClasses.Cards
{
    public abstract class PistolCommonCard : WeaponModifierCard
    {
        protected abstract string Title { get; }
        protected abstract string Stat { get; }
        protected abstract string Amount { get; }

        public override CardDetails Details => new CardDetails
        {
            Title = Title,
            Description = "Requires Glock 17.",
            ModName = WeaponClasses.ModInitials,
            Rarity = RarityUtils.GetRarity("Common"),
            Theme = CardThemeColor.CardThemeColorType.ColdBlue,
            Stats = new[]
            {
                new CardInfoStat
                {
                    positive = true,
                    stat = Stat,
                    amount = Amount,
                    simepleAmount = CardInfoStat.SimpleAmount.notAssigned
                }
            }
        };

        public override void Callback()
        {
            gameObject.GetOrAddComponent<ClassNameMono>().className = PistolClass.name;
        }

        public override void SetupCard(CardInfo cardInfo, Gun gun, ApplyCardStats cardStats, CharacterStatModifiers statModifiers, Block block)
        {
            cardInfo.allowMultiple = true;
        }
    }

    public sealed class ExtraRound : PistolCommonCard
    {
        internal static CardInfo card = null!;

        protected override string Title => "Extra Round";
        protected override string Stat => "Ammo";
        protected override string Amount => "+1";

        internal override void ModifyWeapon(ref WeaponStats weapon)
        {
            weapon.Ammo += 1;
        }
    }

    public sealed class HarderHits : PistolCommonCard
    {
        internal static CardInfo card = null!;

        protected override string Title => "Harder Hits";
        protected override string Stat => "Damage";
        protected override string Amount => "+10%";

        internal override void ModifyWeapon(ref WeaponStats weapon)
        {
            weapon.Damage *= 1.10f;
        }
    }

    public sealed class FasterCycle : PistolCommonCard
    {
        internal static CardInfo card = null!;

        protected override string Title => "Faster Cycle";
        protected override string Stat => "Attack Interval";
        protected override string Amount => "-10%";

        internal override void ModifyWeapon(ref WeaponStats weapon)
        {
            weapon.AttackSpeed *= 0.90f;
        }
    }

    public sealed class QuickMag : PistolCommonCard
    {
        private const float ReloadFactor = 0.90f;
        internal static CardInfo card = null!;

        protected override string Title => "Quick Mag";
        protected override string Stat => "Reload Time";
        protected override string Amount => "-10%";

        public override void SetupCard(CardInfo cardInfo, Gun gun, ApplyCardStats cardStats, CharacterStatModifiers statModifiers, Block block)
        {
            base.SetupCard(cardInfo, gun, cardStats, statModifiers, block);
            // Vanilla applies this factor to GunAmmo's reload timer. The profile rebuild keeps that timer.
            gun.reloadTime = ReloadFactor;
        }

        internal override void ModifyWeapon(ref WeaponStats weapon)
        {
            weapon.ReloadTime *= ReloadFactor;
        }
    }

    public sealed class HotLoad : PistolCommonCard
    {
        internal static CardInfo card = null!;

        protected override string Title => "Hot Load";
        protected override string Stat => "Projectile Speed";
        protected override string Amount => "+10%";

        internal override void ModifyWeapon(ref WeaponStats weapon)
        {
            weapon.ProjectileSpeed *= 1.10f;
        }
    }
}
