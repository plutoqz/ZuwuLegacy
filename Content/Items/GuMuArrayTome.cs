using Terraria;using Terraria.ID;using Terraria.ModLoader;
namespace ZuwuLegacy.Content.Items
{
    /// <summary>古木阵书 �?封印师阵法书武器</summary>
    public class GuMuArrayTome : ModItem
    {
        public override void SetStaticDefaults() { Item.ResearchUnlockCount = 1; }
        public override void SetDefaults()
        {
            Item.damage = 22; Item.DamageType = DamageClass.Magic;
            Item.width = 28; Item.height = 28;
            Item.useTime = 35; Item.useAnimation = 35;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.knockBack = 1.5f; Item.crit = 6;
            Item.value = Item.sellPrice(0,0,80,0); Item.rare = ItemRarityID.Green;
            Item.UseSound = SoundID.Item42; Item.autoReuse = true;
            Item.shoot = ProjectileID.NettleBurstRight; Item.shootSpeed = 0f;
            Item.mana = 0; Item.noMelee = true;
        }
        public override void AddRecipes()
        {
            Recipe r = CreateRecipe(); r.AddIngredient(ModContent.ItemType<GuMuBar>(), 8);
            r.AddIngredient(ModContent.ItemType<GouMangSprout>(), 3); r.AddTile(TileID.Anvils); r.Register();
        }
    }
}
