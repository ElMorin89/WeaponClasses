using ClassesManagerReborn.Util;
using RarityLib.Utils;
using UnboundLib;
using UnityEngine;

namespace WeaponClasses.Cards
{
    public abstract class PistolRarityCard : WeaponModifierCard
    {
        protected abstract string Title { get; }
        protected abstract string RarityName { get; }
        protected abstract CardInfoStat[] Stats { get; }
        protected virtual string Description => "Requires Glock 17.";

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
            gameObject.GetOrAddComponent<ClassNameMono>().className = PistolClass.name;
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

    public sealed class Compensator : PistolRarityCard
    {
        internal const float RecoilReduction = 30f;
        internal static CardInfo card = null!;

        protected override string Title => "Compensator";
        protected override string RarityName => "Uncommon";
        protected override CardInfoStat[] Stats => new[] { Stat("Recoil", "-30") };

        internal override void ModifyWeapon(ref WeaponStats weapon)
        {
            weapon.Recoil = Mathf.Max(0f, weapon.Recoil - RecoilReduction);
        }
    }

    public sealed class DutyLoad : PistolRarityCard
    {
        internal const float DamageFactor = 1.40f;
        internal const float SizeBonus = 0.10f;
        internal static CardInfo card = null!;

        protected override string Title => "Duty Load";
        protected override string RarityName => "Rare";
        protected override CardInfoStat[] Stats => new[]
        {
            Stat("Damage", "+40%"),
            Stat("Projectile Size", "+0.10")
        };

        internal override void ModifyWeapon(ref WeaponStats weapon)
        {
            weapon.Damage *= DamageFactor;
            weapon.ProjectileRadiusBonus += SizeBonus;
        }
    }

    public sealed class MeasuredShot : PistolRarityCard
    {
        internal const float DamageFactor = 2f;
        internal const float IntervalFactor = 1.25f;
        internal static CardInfo card = null!;

        protected override string Title => "Measured Shot";
        protected override string RarityName => "Legendary";
        protected override CardInfoStat[] Stats => new[]
        {
            Stat("Damage", "+100%"),
            Stat("Attack Interval", "+25%", false)
        };

        internal override void ModifyWeapon(ref WeaponStats weapon)
        {
            weapon.Damage *= DamageFactor;
            weapon.AttackSpeed *= IntervalFactor;
        }
    }
}
