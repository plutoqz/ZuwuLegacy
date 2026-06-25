using Terraria;using Terraria.ID;using Terraria.ModLoader;
namespace ZuwuLegacy.Content.Items
{
    public class GuMuSword : ModItem
    {
        public override void SetStaticDefaults() { Item.ResearchUnlockCount = 1; }
        public override void SetDefaults()
        {
            Item.damage = 28; Item.DamageType = DamageClass.Melee;
            Item.width = 38; Item.height = 38;
            Item.useTime = 25; Item.useAnimation = 25;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.knockBack = 5f; Item.crit = 6;
            Item.value = Item.sellPrice(0,0,90,0); Item.rare = ItemRarityID.Green;
            Item.UseSound = SoundID.Item1; Item.autoReuse = true;
        }
        public override void OnHitNPC(Player player, NPC target, NPC.HitInfo hit, int dmg)
        {
            if (player.whoAmI == Main.myPlayer && player.statLife < player.statLifeMax2)
                player.HealEffect(1); player.statLife = Math.Min(player.statLife + 1, player.statLifeMax2);
        }
        public override void AddRecipes()
        {
            Recipe r = CreateRecipe(); r.AddIngredient(ModContent.ItemType<GuMuBar>(), 10);
            r.AddIngredient(ModContent.ItemType<GouMangSprout>(), 3); r.AddTile(TileID.Anvils); r.Register();
        }
    }
}
