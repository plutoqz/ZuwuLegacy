using Terraria;using Terraria.ID;using Terraria.ModLoader;
namespace ZuwuLegacy.Content.Items
{
    public class WoodElementSeal : ModItem
    {
        public override void SetStaticDefaults(){Item.ResearchUnlockCount=1;}
        public override void SetDefaults(){Item.width=24;Item.height=24;Item.maxStack=1;Item.value=Item.sellPrice(2,0,0,0);Item.rare=ItemRarityID.Orange;}
        public override void AddRecipes(){Recipe r=CreateRecipe();r.AddIngredient(ModContent.ItemType<GouMangCore>(),1);r.AddIngredient(ModContent.ItemType<GuMuBar>(),15);r.AddIngredient(ModContent.ItemType<GouMangSprout>(),5);r.AddTile(TileID.Anvils);r.Register();}
    }
}
