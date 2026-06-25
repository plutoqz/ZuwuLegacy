using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace ZuwuLegacy.Content.Items
{
    public class GuMuBar : ModItem
    {
        public override void SetStaticDefaults() { Item.ResearchUnlockCount = 25; }
        public override void SetDefaults()
        {
            Item.width = 20; Item.height = 20;
            Item.maxStack = Item.CommonMaxStack;
            Item.value = Item.sellPrice(silver: 50);
            Item.rare = ItemRarityID.Green;
        }
        public override void AddRecipes()
        {
            Recipe r = CreateRecipe();
            r.AddIngredient(ModContent.ItemType<GuMuCrystalItem>(), 4);
            r.AddTile(TileID.Furnaces);
            r.Register();
        }
    }
}
