using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace ZuwuLegacy.Content.Items
{
    public class GoldElementSeal : ModItem
    {
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 1;
        }

        public override void SetDefaults()
        {
            Item.width = 24;
            Item.height = 24;
            Item.maxStack = 1;
            Item.value = Item.sellPrice(gold: 2);
            Item.rare = ItemRarityID.Orange;
        }

        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient(ModContent.ItemType<RushouCore>(), 1);
            recipe.AddIngredient(ModContent.ItemType<XuanJinBar>(), 15);
            recipe.AddIngredient(ModContent.ItemType<RushouGold>(), 5);
            recipe.AddTile(TileID.Anvils);
            recipe.Register();
        }
    }
}
