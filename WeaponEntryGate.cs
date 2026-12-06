using System.Collections;
using ClassesManagerReborn;
using HarmonyLib;
using UnboundLib.GameModes;
using WeaponClasses.Cards;

namespace WeaponClasses
{
    [HarmonyPatch(typeof(ModdingUtils.Utils.Cards), nameof(ModdingUtils.Utils.Cards.PlayerIsAllowedCard))]
    internal static class WeaponEntryGate
    {
        internal static IEnumerator OnGameStart(IGameModeHandler gameMode)
        {
            ClassesManager.Force_Class.Value = true;
            yield break;
        }

        [HarmonyAfter("root.classes.manager.reborn")]
        private static void Postfix(Player player, CardInfo card, ref bool __result)
        {
            if (!__result || !player || !card)
            {
                return;
            }

            foreach (var ownedCard in player.data.currentCards)
            {
                if (ownedCard && IsWeaponEntry(ownedCard))
                {
                    return;
                }
            }

            __result = ClassesRegistry.GetClassInfos(CardType.Entry).Contains(card);
        }

        private static bool IsWeaponEntry(CardInfo card)
        {
            return card == PistolCard0.card || card == ShotgunCard0.card || card == SMGCard.card || card == AssaultRifleCard.card || card == SniperCard.card;
        }
    }
}
