using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ZuwuLegacy.Content.Tiles;

namespace ZuwuLegacy.Content.Items
{
    public class TangBrickItem : ModItem
    {
        public override string Texture => "ZuwuLegacy/Content/Tiles/TangBrick";

        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 100;
        }

        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(ModContent.TileType<TangBrick>());
            Item.width = 16;
            Item.height = 16;
            Item.maxStack = Item.CommonMaxStack;
            Item.value = Item.sellPrice(copper: 1);
            Item.rare = ItemRarityID.White;
        }
    }
}

