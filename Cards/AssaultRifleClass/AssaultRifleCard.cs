using RarityLib.Utils;
using ModsPlus;
using UnboundLib;
using ClassesManagerReborn.Util;

namespace WeaponClasses.Cards
{
    public class AssaultRifleCard : WeaponProfileCard
    {
        internal const float BulletDiameterMm = 5.60f;
        internal const int BurstCount = 3;
        internal const float BurstGap = 0.05f;
        internal const float BaseRecoil = 120f;

        internal static CardInfo card = null!;

        public override void Callback()
        {
            gameObject.GetOrAddComponent<ClassNameMono>().className = AssaultRifleClass.name;
        }

        public override CardDetails Details => new CardDetails
        {
            Title = "Assault Rifle",
            Description = "Medium range, three-shot burst.",
            ModName = WeaponClasses.ModInitials,
            Rarity = RarityUtils.GetRarity("Common"),
            Theme = CardThemeColor.CardThemeColorType.EvilPurple,
            Stats = new[]
            {
                new CardInfoStat
                {
                    positive = true,
                    stat = "damage",
                    amount = "0.40",
                    simepleAmount = CardInfoStat.SimpleAmount.notAssigned
                },
                new CardInfoStat
                {
                    positive = true,
                    stat = "attackSpeed",
                    amount = "0.50",
                    simepleAmount = CardInfoStat.SimpleAmount.notAssigned
                },
                new CardInfoStat
                {
                    positive = true,
                    stat = "reloadTime",
                    amount = "1.40",
                    simepleAmount = CardInfoStat.SimpleAmount.notAssigned
                },
                new CardInfoStat
                {
                    positive = true,
                    stat = "ammo",
                    amount = "15",
                    simepleAmount = CardInfoStat.SimpleAmount.notAssigned
                },
                new CardInfoStat
                {
                    positive = true,
                    stat = "numberOfProjectiles",
                    amount = "1",
                    simepleAmount = CardInfoStat.SimpleAmount.notAssigned
                },
                new CardInfoStat
                {
                    positive = true,
                    stat = "bursts",
                    amount = "3",
                    simepleAmount = CardInfoStat.SimpleAmount.notAssigned
                },
                new CardInfoStat
                {
                    positive = true,
                    stat = "timeBetweenBullets",
                    amount = "0.05",
                    simepleAmount = CardInfoStat.SimpleAmount.notAssigned
                },
                new CardInfoStat
                {
                    positive = false,
                    stat = "autoFire",
                    amount = "false",
                    simepleAmount = CardInfoStat.SimpleAmount.notAssigned
                }
            }
        };

        internal override WeaponStats BaseStats => new WeaponStats
        {
            Damage = 0.40f,
            AttackSpeed = 0.50f,
            ReloadTime = 1.40f,
            Ammo = 15,
            Projectiles = 1,
            Spread = 0.04f,
            ProjectileSpeed = 1.75f,
            ProjectileSimulationSpeed = 1f,
            Drag = 0f,
            BulletLifetime = 0.80f,
            DisallowAutofire = true,
            Recoil = BaseRecoil,
            ProjectileRadiusBonus = BulletDiameterMm * WeaponStats.ProjectileRadiusPerMillimeter,
            Bursts = BurstCount,
            TimeBetweenBullets = BurstGap,
        };
    }
}
