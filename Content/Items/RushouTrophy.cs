using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ZuwuLegacy.Content.Tiles;

namespace ZuwuLegacy.Content.Items
{
    public class RushouTrophy : ModItem
    {
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 1;
        }

        public override void SetDefaults()
        {
            Item.width = 30;
            Item.height = 30;
            Item.maxStack = 1;
            Item.value = Item.buyPrice(gold: 2);
            Item.rare = ItemRarityID.Green;
            Item.createTile = TileID.BossTrophy;
            Item.placeStyle = 0;
        }
    }
}
