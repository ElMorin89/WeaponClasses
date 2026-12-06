using RarityLib.Utils;
using ModsPlus;

namespace WeaponClasses.Cards
{
    public class UncommonReloadSpeed : WeaponModifierCard
    {
        internal static CardInfo card = null;
        public override CardDetails Details => new CardDetails
        {
            Title = "ReloadSpeed++",
            Description = "Reload 25% Faster",
            ModName = WeaponClasses.GlobalModInitials,
            //Art = KFC.ArtAssets.LoadAsset<GameObject>("C_RiftWalker"),
            Rarity = RarityUtils.GetRarity("Uncommon"),
            Theme = CardThemeColor.CardThemeColorType.FirepowerYellow,
            Stats = new[]
            {
                new CardInfoStat()
                {
                    positive = true,
                    stat = "Reload",
                    amount = "+25%",
                    simepleAmount = CardInfoStat.SimpleAmount.notAssigned
                }
            }
        };
        internal override void ModifyWeapon(ref WeaponStats weapon)
        {
            weapon.ReloadTime *= 0.75f;
        }
    }
}