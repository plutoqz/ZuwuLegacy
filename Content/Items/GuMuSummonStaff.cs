using Terraria;using Terraria.ID;using Terraria.ModLoader;
namespace ZuwuLegacy.Content.Items
{
    public class GuMuSummonStaff : ModItem
    {
        public override void SetStaticDefaults() { Item.ResearchUnlockCount = 1; }
        public override void SetDefaults()
        {
            Item.damage = 17; Item.DamageType = DamageClass.Summon;
            Item.width = 32; Item.height = 32;
            Item.useTime = 32; Item.useAnimation = 32;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.knockBack = 2f; Item.value = Item.sellPrice(0,0,80,0); Item.rare = ItemRarityID.Green;
            Item.UseSound = SoundID.Item44; Item.autoReuse = true;
            Item.shoot = ProjectileID.Hornet; Item.shootSpeed = 10f;
            Item.mana = 10; Item.noMelee = true;
            Item.buffType = BuffID.Hornet; Item.buffTime = 3600;
        }
        public override void AddRecipes()
        {
            Recipe r = CreateRecipe(); r.AddIngredient(ModContent.ItemType<GuMuBar>(), 8);
            r.AddIngredient(ModContent.ItemType<GouMangSprout>(), 3); r.AddTile(TileID.Anvils); r.Register();
        }
    }
}
