using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ZuwuLegacy.Content.Tiles;

namespace ZuwuLegacy.Content.Items
{
    public class GuMuCrystalItem : ModItem
    {
        public override string Texture => "ZuwuLegacy/Content/Tiles/GuMuCrystal";
        public override void SetStaticDefaults() { Item.ResearchUnlockCount = 25; }
        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(ModContent.TileType<GuMuCrystal>());
            Item.width = 16; Item.height = 16;
            Item.maxStack = Item.CommonMaxStack;
            Item.value = Item.sellPrice(silver: 6);
            Item.rare = ItemRarityID.White;
        }
    }
}
