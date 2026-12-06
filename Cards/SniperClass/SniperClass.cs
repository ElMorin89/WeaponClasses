using ClassesManagerReborn;
using System.Collections;

namespace WeaponClasses.Cards
{
    internal class SniperClass : ClassHandler
    {
        internal static string name = "Sniper";

        public override IEnumerator Init()
        {
            while (!SniperCard.card) yield return null;
            ClassesRegistry.Register(SniperCard.card, CardType.Entry, 1);
        }
    }
}
