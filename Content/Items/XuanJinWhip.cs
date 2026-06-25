using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace ZuwuLegacy.Content.Items
{
    public class XuanJinWhip : ModItem
    {
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 1;
        }

        public override void SetDefaults()
        {
            Item.damage = 16;
            Item.DamageType = DamageClass.SummonMeleeSpeed;
            Item.width = 36;
            Item.height = 36;
            Item.useTime = 28;
            Item.useAnimation = 28;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.knockBack = 3f;
            Item.crit = 4;
            Item.value = Item.sellPrice(silver: 80);
            Item.rare = ItemRarityID.Green;
            Item.UseSound = SoundID.Item152;
            Item.autoReuse = true;
            Item.shoot = ProjectileID.LeatherWhip;
            Item.shootSpeed = 4f;
            Item.noMelee = true;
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
