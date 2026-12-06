using ClassesManagerReborn.Util;
using RarityLib.Utils;
using UnboundLib;
using UnityEngine;

namespace WeaponClasses.Cards
{
    public abstract class ShotgunRarityCard : WeaponModifierCard
    {
        protected abstract string Title { get; }
        protected abstract string RarityName { get; }
        protected abstract CardInfoStat[] Stats { get; }
        protected virtual string Description => "Requires Mossberg 500.";

        public override CardDetails Details => new CardDetails
        {
            Title = Title,
            Description = Description,
            ModName = WeaponClasses.ModInitials,
            Rarity = RarityUtils.GetRarity(RarityName),
            Theme = CardThemeColor.CardThemeColorType.ColdBlue,
            Stats = Stats
        };

        public override void Callback()
        {
            gameObject.GetOrAddComponent<ClassNameMono>().className = ShotgunClass.name;
        }

        public override void SetupCard(CardInfo cardInfo, Gun gun, ApplyCardStats cardStats, CharacterStatModifiers statModifiers, Block block)
        {
            cardInfo.allowMultiple = true;
        }

        protected static CardInfoStat Stat(string stat, string amount, bool positive = true)
        {
            return new CardInfoStat
            {
                positive = positive,
                stat = stat,
                amount = amount,
                simepleAmount = CardInfoStat.SimpleAmount.notAssigned
            };
        }
    }

    public sealed class SnapLoad : ShotgunRarityCard
    {
        internal const float ReloadFactor = 0.85f;
        internal const float SpeedFactor = 1.25f;
        internal static CardInfo card = null!;

        protected override string Title => "Snap Load";
        protected override string RarityName => "Uncommon";
        protected override CardInfoStat[] Stats => new[]
        {
            Stat("Reload Time", "-15%"),
            Stat("Projectile Speed", "+25%")
        };

        public override void SetupCard(CardInfo cardInfo, Gun gun, ApplyCardStats cardStats, CharacterStatModifiers statModifiers, Block block)
        {
            base.SetupCard(cardInfo, gun, cardStats, statModifiers, block);
            // Vanilla applies this factor to GunAmmo's reload timer. The profile rebuild keeps that timer.
            gun.reloadTime = ReloadFactor;
        }

        internal override void ModifyWeapon(ref WeaponStats weapon)
        {
            weapon.ReloadTime *= ReloadFactor;
            weapon.ProjectileSpeed *= SpeedFactor;
        }
    }

    public sealed class ClosePattern : ShotgunRarityCard
    {
        internal const float SizeBonus = 0.15f;
        internal const float DamageFactor = 1.25f;
        internal static CardInfo card = null!;

        protected override string Title => "Close Pattern";
        protected override string RarityName => "Rare";
        protected override CardInfoStat[] Stats => new[]
        {
            Stat("Projectile Size", "+0.15"),
            Stat("Damage", "+25%")
        };

        internal override void ModifyWeapon(ref WeaponStats weapon)
        {
            weapon.ProjectileRadiusBonus += SizeBonus;
            weapon.Damage *= DamageFactor;
        }
    }

    public sealed class FirmStock : ShotgunRarityCard
    {
        internal const float RecoilReduction = 30f;
        internal const float DamageFactor = 1.25f;
        internal static CardInfo card = null!;

        protected override string Title => "Firm Stock";
        protected override string RarityName => "Legendary";
        protected override CardInfoStat[] Stats => new[]
        {
            Stat("Recoil", "-30"),
            Stat("Damage", "+25%")
        };

        internal override void ModifyWeapon(ref WeaponStats weapon)
        {
            weapon.Recoil = Mathf.Max(0f, weapon.Recoil - RecoilReduction);
            weapon.Damage *= DamageFactor;
        }
    }
}
