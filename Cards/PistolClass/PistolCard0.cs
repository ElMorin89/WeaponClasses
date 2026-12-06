using System.Reflection;
using UnityEngine;
using RarityLib.Utils;
using ModsPlus;
using UnboundLib;
//using KFC.MonoBehaviors;
using WeaponClasses.Cards;
using System.Linq;
using System.Collections.Generic;
using System;
using ClassesManagerReborn.Util;

namespace WeaponClasses.Cards
{
    public class PistolCard0 : WeaponProfileCard
    {
        internal const float BaseRecoil = 60f;
        internal const float ProjectileDiameterMm = 9.01f;
        internal static CardInfo card = null;
        public override void Callback()
        {
            gameObject.GetOrAddComponent<ClassNameMono>().className = PistolClass.name;
        }
        public override CardDetails Details => new CardDetails
        {
            Title = "Glock 17",
            Description = "Look at that glock",
            ModName = WeaponClasses.ModInitials,
            //Art = KFC.ArtAssets.LoadAsset<GameObject>("C_RiftWalker"),
            Rarity = RarityUtils.GetRarity("Common"),
            Theme = CardThemeColor.CardThemeColorType.EvilPurple,
            Stats = new[]
            {
                new CardInfoStat()
                {
                    positive = true,
                    stat = "damage",
                    amount = "0.7f",
                    simepleAmount = CardInfoStat.SimpleAmount.notAssigned
                },
                new CardInfoStat()
                {
                    positive = true,
                    stat = "attackSpeed",
                    amount = "0.4f",
                    simepleAmount = CardInfoStat.SimpleAmount.notAssigned
                },
                new CardInfoStat()
                {
                    positive = true,
                    stat = "reloadTime",
                    amount = "1.0f",
                    simepleAmount = CardInfoStat.SimpleAmount.notAssigned
                },
                new CardInfoStat()
                {
                    positive = true,
                    stat = "ammo",
                    amount = "4",
                    simepleAmount = CardInfoStat.SimpleAmount.notAssigned
                },
                new CardInfoStat()
                {
                    positive = true,
                    stat = "numberOfProjectiles",
                    amount = "1",
                    simepleAmount = CardInfoStat.SimpleAmount.notAssigned
                },
                new CardInfoStat()
                {
                    positive = true,
                    stat = "spread",
                    amount = "0f",
                    simepleAmount = CardInfoStat.SimpleAmount.notAssigned
                },
                new CardInfoStat()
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
            Damage = 0.7f,
            AttackSpeed = 0.4f,
            ReloadTime = 1f,
            Ammo = 4,
            Projectiles = 1,
            Spread = 0f,
            ProjectileSpeed = 1f,
            ProjectileSimulationSpeed = 1f,
            Drag = 0f,
            BulletLifetime = 1.10f,
            DisallowAutofire = true,
            Recoil = BaseRecoil,
            ProjectileRadiusBonus = ProjectileDiameterMm * WeaponStats.ProjectileRadiusPerMillimeter,
        };
    }
}

/*
 * isReloading = false;
    damage = 1f;
    reloadTime = 1f;
    reloadTimeAdd = 0f;
    recoilMuiltiplier = 1f;
    gunAmmo.reloadTimeMultiplier = 1f;
    gunAmmo.reloadTimeAdd = 0f;
    knockback = 1f;
    attackSpeed = 0.3f;
    projectileSpeed = 1f;
    projectielSimulatonSpeed = 1f;
    gravity = 1f;
    damageAfterDistanceMultiplier = 1f;
    bulletDamageMultiplier = 1f;
    multiplySpread = 1f;
    shakeM = 1f;
    ammo = 0;
    ammoReg = 0f;
    size = 0f;
    overheatMultiplier = 0f;
    timeToReachFullMovementMultiplier = 0f;
    numberOfProjectiles = 1;
    bursts = 0;
    reflects = 0;
    smartBounce = 0;
    bulletPortal = 0;
    randomBounces = 0;
    timeBetweenBullets = 0f;
    projectileSize = 0f;
    speedMOnBounce = 1f;
    dmgMOnBounce = 1f;
    drag = 0f;
    dragMinSpeed = 1f;
    spread = 0f;
    evenSpread = 0f;
    percentageDamage = 0f;
    cos = 0f;
    slow = 0f;
    chargeNumberOfProjectilesTo = 0f;
    destroyBulletAfter = 0f;
    forceSpecificAttackSpeed = 0f;
    lockGunToDefault = false;
    unblockable = false;
    ignoreWalls = false;
    currentCharge = 0f;
    useCharge = false;
    waveMovement = false;
    teleport = false;
    spawnSkelletonSquare = false;
    explodeNearEnemyRange = 0f;
    explodeNearEnemyDamage = 0f;
    hitMovementMultiplier = 1f;
    isProjectileGun = false;
    defaultCooldown = 1f;
    attackSpeedMultiplier = 1f;
    objectsToSpawn = new ObjectsToSpawn[0];
    GetComponentInChildren<GunAmmo>().maxAmmo = 3;
    GetComponentInChildren<GunAmmo>().ReDrawTotalBullets();
    projectileColor = Color.black;
*/
