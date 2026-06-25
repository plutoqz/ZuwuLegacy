using Terraria;using Terraria.ID;using Terraria.ModLoader;
namespace ZuwuLegacy.Content.Items
{
    [AutoloadEquip(EquipType.Body)]
    public class GuMuChestplate : ModItem
    {
        public override void SetStaticDefaults(){Item.ResearchUnlockCount=1;}
        public override void SetDefaults(){Item.width=30;Item.height=20;Item.defense=7;Item.value=Item.sellPrice(0,1,0,0);Item.rare=ItemRarityID.Green;}
        public override void UpdateEquip(Player p){p.endurance+=0.04f;}
        public override void AddRecipes(){Recipe r=CreateRecipe();r.AddIngredient(ModContent.ItemType<GuMuBar>(),12);r.AddIngredient(ModContent.ItemType<GouMangSprout>(),3);r.AddTile(TileID.Anvils);r.Register();}
    }
}
