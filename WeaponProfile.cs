using System.Runtime.CompilerServices;
using HarmonyLib;
using WeaponClasses.Cards;

namespace WeaponClasses
{
    internal sealed class WeaponProfile
    {
        private static readonly ConditionalWeakTable<Player, WeaponProfile> Profiles = new ConditionalWeakTable<Player, WeaponProfile>();

        private WeaponStats baseStats;

        internal static void SetBase(Player player, WeaponStats stats)
        {
            Profiles.GetValue(player, _ => new WeaponProfile()).baseStats = stats;
        }

        [HarmonyPatch(typeof(ApplyCardStats), "ApplyStats")]
        private static class ApplyStatsPatch
        {
            private static void Prefix(ApplyCardStats __instance, Player ___playerToUpgrade)
            {
                // Custom modifiers also work before a profile exists or on fields it leaves alone.
                var modifier = __instance.GetComponent<WeaponModifierCard>();
                if (!modifier)
                {
                    return;
                }

                var gun = ___playerToUpgrade.GetComponent<Holding>().holdable.GetComponent<Gun>();
                var ammo = gun.GetComponentInChildren<GunAmmo>();
                var weapon = new WeaponStats(gun, ammo);
                modifier.ModifyWeapon(ref weapon);
                weapon.ApplyTo(gun, ammo);
            }

            private static void Postfix(Player ___playerToUpgrade)
            {
                if (!Profiles.TryGetValue(___playerToUpgrade, out var profile))
                {
                    return;
                }

                var weapon = profile.baseStats;
                // ApplyStats has already appended the pick. Replay only gun stats from the card list.
                foreach (var card in ___playerToUpgrade.data.currentCards)
                {
                    if (!card || card.GetComponent<WeaponProfileCard>())
                    {
                        continue;
                    }

                    var modifier = card.GetComponent<WeaponModifierCard>();
                    if (modifier)
                    {
                        modifier.ModifyWeapon(ref weapon);
                    }

                    var cardGun = card.GetComponent<Gun>();
                    if (cardGun)
                    {
                        weapon.ApplyCardGunStats(cardGun);
                    }
                }

                var gun = ___playerToUpgrade.GetComponent<Holding>().holdable.GetComponent<Gun>();
                weapon.ApplyTo(gun, gun.GetComponentInChildren<GunAmmo>());
            }
        }

        [HarmonyPatch(typeof(Player), "FullReset")]
        private static class ResetProfilePatch
        {
            private static void Postfix(Player __instance)
            {
                Profiles.Remove(__instance);
            }
        }
    }
}
