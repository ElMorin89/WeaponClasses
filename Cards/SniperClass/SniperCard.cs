using RarityLib.Utils;
using ModsPlus;
using UnboundLib;
using ClassesManagerReborn.Util;

namespace WeaponClasses.Cards
{
    public class SniperCard : WeaponProfileCard
    {
        internal const float BulletDiameterMm = 7.92f;
        internal const float BaseRecoil = 160f;

        internal static CardInfo card = null!;

        public override void Callback()
        {
            gameObject.GetOrAddComponent<ClassNameMono>().className = SniperClass.name;
        }

        public override CardDetails Details => new CardDetails
        {
            Title = "Sniper",
            Description = "Long range, one heavy shot.",
            ModName = WeaponClasses.ModInitials,
            Rarity = RarityUtils.GetRarity("Common"),
            Theme = CardThemeColor.CardThemeColorType.EvilPurple,
            Stats = new[]
            {
                new CardInfoStat
                {
                    positive = true,
                    stat = "damage",
                    amount = "1.60",
                    simepleAmount = CardInfoStat.SimpleAmount.notAssigned
                },
                new CardInfoStat
                {
                    positive = true,
                    stat = "attackSpeed",
                    amount = "1.20",
                    simepleAmount = CardInfoStat.SimpleAmount.notAssigned
                },
                new CardInfoStat
                {
                    positive = true,
                    stat = "reloadTime",
                    amount = "2.20",
                    simepleAmount = CardInfoStat.SimpleAmount.notAssigned
                },
                new CardInfoStat
                {
                    positive = true,
                    stat = "ammo",
                    amount = "5",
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
                    stat = "spread",
                    amount = "0",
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
            Damage = 1.60f,
            AttackSpeed = 1.20f,
            ReloadTime = 2.20f,
            Ammo = 5,
            Projectiles = 1,
            Spread = 0f,
            ProjectileSpeed = 2.50f,
            ProjectileSimulationSpeed = 1f,
            Drag = 0f,
            BulletLifetime = 1.20f,
            DisallowAutofire = true,
            Recoil = BaseRecoil,
            ProjectileRadiusBonus = BulletDiameterMm * WeaponStats.ProjectileRadiusPerMillimeter,
            Bursts = 0,
            TimeBetweenBullets = 0f,
        };
    }
}
