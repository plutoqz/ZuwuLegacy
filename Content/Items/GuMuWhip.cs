using Terraria;using Terraria.ID;using Terraria.ModLoader;
namespace ZuwuLegacy.Content.Items
{
    public class GuMuWhip : ModItem
    {
        public override void SetStaticDefaults() { Item.ResearchUnlockCount = 1; }
        public override void SetDefaults()
        {
            Item.damage = 20; Item.DamageType = DamageClass.SummonMeleeSpeed;
            Item.width = 36; Item.height = 36;
            Item.useTime = 27; Item.useAnimation = 27;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.knockBack = 4f; Item.crit = 6;
            Item.value = Item.sellPrice(0,0,90,0); Item.rare = ItemRarityID.Green;
            Item.UseSound = SoundID.Item152; Item.autoReuse = true;
            Item.shoot = ProjectileID.LeatherWhip; Item.shootSpeed = 4f; Item.noMelee = true;
        }
        public override bool? OnHitNPC(Player player, NPC target, NPC.HitInfo hit, int dmg)
        {
            if (player.whoAmI == Main.myPlayer) { player.HealEffect(2); player.statLife += 2; }
            return null;
        }
        public override void AddRecipes()
        {
            Recipe r = CreateRecipe(); r.AddIngredient(ModContent.ItemType<GuMuBar>(), 10);
            r.AddIngredient(ModContent.ItemType<GouMangSprout>(), 2); r.AddTile(TileID.Anvils); r.Register();
        }
    }
}
