using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ZuwuLegacy.Content.Tiles;

namespace ZuwuLegacy.Content.Items
{
    public class XuanJinOreItem : ModItem
    {
        public override string Texture => "ZuwuLegacy/Content/Tiles/XuanJinOre";

        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 25;
        }

        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(ModContent.TileType<XuanJinOre>());
            Item.width = 16;
            Item.height = 16;
            Item.maxStack = Item.CommonMaxStack;
            Item.value = Item.sellPrice(silver: 5);
            Item.rare = ItemRarityID.White;
        }
    }
}
