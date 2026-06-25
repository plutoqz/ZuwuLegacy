using Terraria;using Terraria.ID;using Terraria.ModLoader;
namespace ZuwuLegacy.Content.Items
{
    public class GuMuStaff : ModItem
    {
        public override void SetStaticDefaults() { Item.ResearchUnlockCount = 1; }
        public override void SetDefaults()
        {
            Item.damage = 26; Item.DamageType = DamageClass.Magic;
            Item.width = 32; Item.height = 32;
            Item.useTime = 32; Item.useAnimation = 32;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.knockBack = 3.5f; Item.crit = 8;
            Item.value = Item.sellPrice(0,0,80,0); Item.rare = ItemRarityID.Green;
            Item.UseSound = SoundID.Item43; Item.autoReuse = true;
            Item.shoot = ProjectileID.PoisonedKnife; Item.shootSpeed = 8f;
            Item.mana = 8; Item.noMelee = true;
        }
        public override void AddRecipes()
        {
            Recipe r = CreateRecipe(); r.AddIngredient(ModContent.ItemType<GuMuBar>(), 8);
            r.AddIngredient(ModContent.ItemType<GouMangSprout>(), 3); r.AddTile(TileID.Anvils); r.Register();
        }
    }
}
