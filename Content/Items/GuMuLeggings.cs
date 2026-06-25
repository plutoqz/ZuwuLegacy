using Terraria;using Terraria.ID;using Terraria.ModLoader;
namespace ZuwuLegacy.Content.Items
{
    [AutoloadEquip(EquipType.Legs)]
    public class GuMuLeggings : ModItem
    {
        public override void SetStaticDefaults(){Item.ResearchUnlockCount=1;}
        public override void SetDefaults(){Item.width=22;Item.height=16;Item.defense=4;Item.value=Item.sellPrice(0,0,85,0);Item.rare=ItemRarityID.Green;}
        public override void UpdateEquip(Player p){p.moveSpeed+=0.10f;}
        public override void AddRecipes(){Recipe r=CreateRecipe();r.AddIngredient(ModContent.ItemType<GuMuBar>(),10);r.AddIngredient(ModContent.ItemType<GouMangSprout>(),2);r.AddTile(TileID.Anvils);r.Register();}
    }
}
