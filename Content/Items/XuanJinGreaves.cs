using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace ZuwuLegacy.Content.Items
{
    [AutoloadEquip(EquipType.Legs)]
    public class XuanJinGreaves : ModItem
    {
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 1;
        }

        public override void SetDefaults()
        {
            Item.width = 22;
            Item.height = 16;
            Item.defense = 3;
            Item.value = Item.sellPrice(silver: 75);
            Item.rare = ItemRarityID.Green;
        }

        public override void UpdateEquip(Player player)
        {
            player.moveSpeed += 0.05f;
        }

        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient(ModContent.ItemType<XuanJinBar>(), 10);
            recipe.AddIngredient(ModContent.ItemType<RushouGold>(), 2);
            recipe.AddTile(TileID.Anvils);
            recipe.Register();
        }
    }
}
