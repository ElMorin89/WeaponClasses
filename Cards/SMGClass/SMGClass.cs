using ClassesManagerReborn;
using System.Collections;

namespace WeaponClasses.Cards
{
    internal class SMGClass : ClassHandler
    {
        internal static string name = "SMG";

        public override IEnumerator Init()
        {
            while (!(SMGCard.card && SMGMoreAmmo.card)) yield return null;
            ClassesRegistry.Register(SMGCard.card, CardType.Entry, 1);
            ClassesRegistry.Register(SMGMoreAmmo.card, CardType.Card, SMGCard.card, 5);

            while (!(ExtraStick.card && HarderSpray.card && FasterSpray.card && TighterSpray.card && QuickSwap.card)) yield return null;
            ClassesRegistry.Register(ExtraStick.card, CardType.Card, SMGCard.card);
            ClassesRegistry.Register(HarderSpray.card, CardType.Card, SMGCard.card);
            ClassesRegistry.Register(FasterSpray.card, CardType.Card, SMGCard.card);
            ClassesRegistry.Register(TighterSpray.card, CardType.Card, SMGCard.card);
            ClassesRegistry.Register(QuickSwap.card, CardType.Card, SMGCard.card);

            while (!(MagChange.card && TrackedSpray.card && LongSpray.card)) yield return null;
            ClassesRegistry.Register(MagChange.card, CardType.Card, SMGCard.card);
            ClassesRegistry.Register(TrackedSpray.card, CardType.Card, SMGCard.card);
            ClassesRegistry.Register(LongSpray.card, CardType.Card, SMGCard.card);
        }
    }
}
