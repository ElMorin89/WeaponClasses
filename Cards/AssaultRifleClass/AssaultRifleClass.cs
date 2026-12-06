using ClassesManagerReborn;
using System.Collections;

namespace WeaponClasses.Cards
{
    internal class AssaultRifleClass : ClassHandler
    {
        internal static string name = "Assault Rifle";

        public override IEnumerator Init()
        {
            while (!AssaultRifleCard.card) yield return null;
            ClassesRegistry.Register(AssaultRifleCard.card, CardType.Entry, 1);
        }
    }
}
