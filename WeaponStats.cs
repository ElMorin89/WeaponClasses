using UnityEngine;

namespace WeaponClasses
{
    internal struct WeaponStats
    {
        // Stylized conversion from caliber to the additive ROUNDS player-hit radius.
        internal const float ProjectileRadiusPerMillimeter = 0.01f;

        internal float Damage;
        internal float AttackSpeed;
        internal float ReloadTime;
        internal int Ammo;
        internal int Projectiles;
        internal float Spread;
        internal float ProjectileSpeed;
        internal float ProjectileSimulationSpeed;
        internal float Drag;
        internal float BulletLifetime;
        internal bool DisallowAutofire;
        internal float Recoil;
        internal float ProjectileRadiusBonus;
        internal int Bursts;
        internal float TimeBetweenBullets;

        internal WeaponStats(Gun gun, GunAmmo ammo)
        {
            Damage = gun.damage;
            AttackSpeed = gun.attackSpeed;
            ReloadTime = gun.reloadTime;
            Ammo = ammo.maxAmmo;
            Projectiles = gun.numberOfProjectiles;
            Spread = gun.spread;
            ProjectileSpeed = gun.projectileSpeed;
            ProjectileSimulationSpeed = gun.projectielSimulatonSpeed;
            Drag = gun.drag;
            BulletLifetime = gun.destroyBulletAfter;
            DisallowAutofire = gun.dontAllowAutoFire;
            Recoil = gun.recoil;
            ProjectileRadiusBonus = gun.size;
            Bursts = gun.bursts;
            TimeBetweenBullets = gun.timeBetweenBullets;
        }

        internal void ApplyCardGunStats(Gun cardGun)
        {
            // Same rules as ApplyStats and CopyGunStats for the fields owned by the profile.
            Ammo = Mathf.Clamp(Ammo + cardGun.ammo, 1, 90);
            float damageWeight = 1f;
            if (cardGun.numberOfProjectiles != 0 && Projectiles != 1)
            {
                damageWeight = cardGun.numberOfProjectiles / ((float)cardGun.numberOfProjectiles + Projectiles);
            }
            Damage *= 1f - damageWeight * (1f - cardGun.damage);
            if (Damage < 0.25f)
            {
                Damage = 0.25f;
            }

            AttackSpeed *= cardGun.attackSpeed;
            Projectiles += cardGun.numberOfProjectiles;
            ProjectileRadiusBonus += cardGun.size;
            Spread += cardGun.spread;
            ProjectileSpeed *= cardGun.projectileSpeed;
            ProjectileSimulationSpeed *= cardGun.projectielSimulatonSpeed;
            Drag += cardGun.drag;
            DisallowAutofire |= cardGun.dontAllowAutoFire;
            Bursts += cardGun.bursts;
            TimeBetweenBullets += cardGun.timeBetweenBullets;
            if (cardGun.destroyBulletAfter != 0f)
            {
                BulletLifetime = cardGun.destroyBulletAfter;
            }
        }

        internal void ApplyTo(Gun gun, GunAmmo ammo)
        {
            gun.damage = Damage;
            gun.attackSpeed = AttackSpeed;
            gun.reloadTime = ReloadTime;
            ammo.maxAmmo = Ammo;
            gun.numberOfProjectiles = Projectiles;
            gun.spread = Spread;
            gun.projectileSpeed = ProjectileSpeed;
            gun.projectielSimulatonSpeed = ProjectileSimulationSpeed;
            gun.drag = Drag;
            gun.destroyBulletAfter = BulletLifetime;
            gun.dontAllowAutoFire = DisallowAutofire;
            gun.recoil = Recoil;
            gun.size = ProjectileRadiusBonus;
            gun.bursts = Bursts;
            gun.timeBetweenBullets = TimeBetweenBullets;
        }
    }
}
