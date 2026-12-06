using RarityLib.Utils;
using ModsPlus;

namespace WeaponClasses.Cards
{
    public class UncommonMoreDamage : WeaponModifierCard
    {
        internal static CardInfo card = null;
        public override CardDetails Details => new CardDetails
        {
            Title = "Damage++",
            Description = "Get 25% bonus damage",
            ModName = WeaponClasses.GlobalModInitials,
            //Art = KFC.ArtAssets.LoadAsset<GameObject>("C_RiftWalker"),
            Rarity = RarityUtils.GetRarity("Uncommon"),
            Theme = CardThemeColor.CardThemeColorType.FirepowerYellow,
            Stats = new[]
            {
                new CardInfoStat()
                {
                    positive = true,
                    stat = "Damage",
                    amount = "+25%",
                    simepleAmount = CardInfoStat.SimpleAmount.notAssigned
                }
            }
        };
        internal override void ModifyWeapon(ref WeaponStats weapon)
        {
            weapon.Damage *= 1.25f;
        }
    }
}