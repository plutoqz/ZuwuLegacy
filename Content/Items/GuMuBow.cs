using Terraria;using Terraria.ID;using Terraria.ModLoader;
namespace ZuwuLegacy.Content.Items
{
    public class GuMuBow : ModItem
    {
        public override void SetStaticDefaults() { Item.ResearchUnlockCount = 1; }
        public override void SetDefaults()
        {
            Item.damage = 22; Item.DamageType = DamageClass.Ranged;
            Item.width = 28; Item.height = 54;
            Item.useTime = 26; Item.useAnimation = 26;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.knockBack = 2.5f; Item.crit = 6;
            Item.value = Item.sellPrice(0,0,80,0); Item.rare = ItemRarityID.Green;
            Item.UseSound = SoundID.Item5; Item.autoReuse = true;
            Item.shoot = ProjectileID.WoodenArrowFriendly; Item.shootSpeed = 7.5f;
            Item.useAmmo = AmmoID.Arrow; Item.noMelee = true;
        }
        public override void AddRecipes()
        {
            Recipe r = CreateRecipe(); r.AddIngredient(ModContent.ItemType<GuMuBar>(), 8);
            r.AddIngredient(ModContent.ItemType<GouMangSprout>(), 3); r.AddTile(TileID.Anvils); r.Register();
        }
    }
}
