using ClassesManagerReborn.Util;
using RarityLib.Utils;
using UnboundLib;

namespace WeaponClasses.Cards
{
    public abstract class SMGCommonCard : WeaponModifierCard
    {
        protected abstract string Title { get; }
        protected abstract string Stat { get; }
        protected abstract string Amount { get; }

        public override CardDetails Details => new CardDetails
        {
            Title = Title,
            Description = "Requires SMG.",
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
            gameObject.GetOrAddComponent<ClassNameMono>().className = SMGClass.name;
        }

        public override void SetupCard(CardInfo cardInfo, Gun gun, ApplyCardStats cardStats, CharacterStatModifiers statModifiers, Block block)
        {
            cardInfo.allowMultiple = true;
        }
    }

    public sealed class ExtraStick : SMGCommonCard
    {
        internal static CardInfo card = null!;

        protected override string Title => "Extra Stick";
        protected override string Stat => "Ammo";
        protected override string Amount => "+2";

        internal override void ModifyWeapon(ref WeaponStats weapon)
        {
            weapon.Ammo += 2;
        }
    }

    public sealed class HarderSpray : SMGCommonCard
    {
        internal static CardInfo card = null!;

        protected override string Title => "Harder Spray";
        protected override string Stat => "Damage";
        protected override string Amount => "+10%";

        internal override void ModifyWeapon(ref WeaponStats weapon)
        {
            weapon.Damage *= 1.10f;
        }
    }

    public sealed class FasterSpray : SMGCommonCard
    {
        internal static CardInfo card = null!;

        protected override string Title => "Faster Spray";
        protected override string Stat => "Attack Interval";
        protected override string Amount => "-10%";

        internal override void ModifyWeapon(ref WeaponStats weapon)
        {
            weapon.AttackSpeed *= 0.90f;
        }
    }

    public sealed class TighterSpray : SMGCommonCard
    {
        internal static CardInfo card = null!;

        protected override string Title => "Tighter Spray";
        protected override string Stat => "Spread";
        protected override string Amount => "-10%";

        internal override void ModifyWeapon(ref WeaponStats weapon)
        {
            weapon.Spread *= 0.90f;
        }
    }

    public sealed class QuickSwap : SMGCommonCard
    {
        private const float ReloadFactor = 0.90f;
        internal static CardInfo card = null!;

        protected override string Title => "Quick Swap";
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
