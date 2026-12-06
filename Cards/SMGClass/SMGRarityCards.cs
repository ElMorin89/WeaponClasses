using ClassesManagerReborn.Util;
using RarityLib.Utils;
using UnboundLib;
using UnityEngine;

namespace WeaponClasses.Cards
{
    public abstract class SMGRarityCard : WeaponModifierCard
    {
        protected abstract string Title { get; }
        protected abstract string RarityName { get; }
        protected abstract CardInfoStat[] Stats { get; }
        protected virtual string Description => "Requires SMG.";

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
            gameObject.GetOrAddComponent<ClassNameMono>().className = SMGClass.name;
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

    public sealed class MagChange : SMGRarityCard
    {
        internal const int AmmoBonus = 1;
        internal const float ReloadFactor = 0.85f;
        internal static CardInfo card = null!;

        protected override string Title => "Mag Change";
        protected override string RarityName => "Uncommon";
        protected override CardInfoStat[] Stats => new[]
        {
            Stat("Ammo", "+1"),
            Stat("Reload Time", "-15%")
        };

        public override void SetupCard(CardInfo cardInfo, Gun gun, ApplyCardStats cardStats, CharacterStatModifiers statModifiers, Block block)
        {
            base.SetupCard(cardInfo, gun, cardStats, statModifiers, block);
            // Vanilla applies this factor to GunAmmo's reload timer. The profile rebuild keeps that timer.
            gun.reloadTime = ReloadFactor;
        }

        internal override void ModifyWeapon(ref WeaponStats weapon)
        {
            weapon.Ammo = Mathf.Clamp(weapon.Ammo + AmmoBonus, 1, 90);
            weapon.ReloadTime *= ReloadFactor;
        }
    }

    public sealed class TrackedSpray : SMGRarityCard
    {
        internal const float IntervalFactor = 0.60f;
        internal const float RecoilReduction = 15f;
        internal static CardInfo card = null!;

        protected override string Title => "Tracked Spray";
        protected override string RarityName => "Rare";
        protected override CardInfoStat[] Stats => new[]
        {
            Stat("Attack Interval", "-40%"),
            Stat("Recoil", "-15")
        };

        internal override void ModifyWeapon(ref WeaponStats weapon)
        {
            weapon.AttackSpeed *= IntervalFactor;
            weapon.Recoil = Mathf.Max(0f, weapon.Recoil - RecoilReduction);
        }
    }

    public sealed class LongSpray : SMGRarityCard
    {
        internal const int AmmoBonus = 4;
        internal const float IntervalFactor = 0.75f;
        internal static CardInfo card = null!;

        protected override string Title => "Long Spray";
        protected override string RarityName => "Legendary";
        protected override CardInfoStat[] Stats => new[]
        {
            Stat("Ammo", "+4"),
            Stat("Attack Interval", "-25%")
        };

        internal override void ModifyWeapon(ref WeaponStats weapon)
        {
            weapon.Ammo = Mathf.Clamp(weapon.Ammo + AmmoBonus, 1, 90);
            weapon.AttackSpeed *= IntervalFactor;
        }
    }
}
