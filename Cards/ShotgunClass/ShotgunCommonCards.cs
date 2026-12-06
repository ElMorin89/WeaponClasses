using ClassesManagerReborn.Util;
using RarityLib.Utils;
using UnboundLib;

namespace WeaponClasses.Cards
{
    public abstract class ShotgunCommonCard : WeaponModifierCard
    {
        protected abstract string Title { get; }
        protected abstract string Stat { get; }
        protected abstract string Amount { get; }

        public override CardDetails Details => new CardDetails
        {
            Title = Title,
            Description = "Requires Mossberg 500.",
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
            gameObject.GetOrAddComponent<ClassNameMono>().className = ShotgunClass.name;
        }

        public override void SetupCard(CardInfo cardInfo, Gun gun, ApplyCardStats cardStats, CharacterStatModifiers statModifiers, Block block)
        {
            cardInfo.allowMultiple = true;
        }
    }

    public sealed class ExtraShell : ShotgunCommonCard
    {
        internal static CardInfo card = null!;

        protected override string Title => "Extra Shell";
        protected override string Stat => "Ammo";
        protected override string Amount => "+1";

        internal override void ModifyWeapon(ref WeaponStats weapon)
        {
            weapon.Ammo += 1;
        }
    }

    public sealed class HeavierShot : ShotgunCommonCard
    {
        internal static CardInfo card = null!;

        protected override string Title => "Heavier Shot";
        protected override string Stat => "Damage";
        protected override string Amount => "+10%";

        internal override void ModifyWeapon(ref WeaponStats weapon)
        {
            weapon.Damage *= 1.10f;
        }
    }

    public sealed class TighterChoke : ShotgunCommonCard
    {
        internal static CardInfo card = null!;

        protected override string Title => "Tighter Choke";
        protected override string Stat => "Spread";
        protected override string Amount => "-10%";

        internal override void ModifyWeapon(ref WeaponStats weapon)
        {
            weapon.Spread *= 0.90f;
        }
    }

    public sealed class ExtraPellet : ShotgunCommonCard
    {
        internal static CardInfo card = null!;

        protected override string Title => "Extra Pellet";
        protected override string Stat => "Projectiles";
        protected override string Amount => "+1";

        internal override void ModifyWeapon(ref WeaponStats weapon)
        {
            weapon.Projectiles += 1;
        }
    }

    public sealed class ShortStroke : ShotgunCommonCard
    {
        private const float ReloadFactor = 0.90f;
        internal static CardInfo card = null!;

        protected override string Title => "Short Stroke";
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
}
