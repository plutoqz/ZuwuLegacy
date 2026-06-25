using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace ZuwuLegacy.Content.Items
{
    public class GouMangSprout : ModItem
    {
        public override void SetStaticDefaults() { Item.ResearchUnlockCount = 25; }
        public override void SetDefaults()
        {
            Item.width = 20; Item.height = 20;
            Item.maxStack = Item.CommonMaxStack;
            Item.value = Item.sellPrice(silver: 25);
            Item.rare = ItemRarityID.Green;
        }
    }
}
