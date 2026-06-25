using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace ZuwuLegacy.Content.Items
{
    /// <summary>
    /// 玄金符箓 �?封印师武器。投掷符纸，着地后生成镇压阵�?    /// 使用原版魔法飞刀弹幕作为占位，实际阵法弹幕待独立实现�?    /// </summary>
    public class XuanJinTalisman : ModItem
    {
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 1;
        }

        public override void SetDefaults()
        {
            Item.damage = 20;
            Item.DamageType = DamageClass.Magic; // TODO: 改为 SealDamageClass
            Item.width = 24;
            Item.height = 24;
            Item.useTime = 25;
            Item.useAnimation = 25;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.knockBack = 2f;
            Item.crit = 4;
            Item.value = Item.sellPrice(silver: 72);
            Item.rare = ItemRarityID.Green;
            Item.UseSound = SoundID.Item42;
            Item.autoReuse = true;
            Item.shoot = ProjectileID.Bee;
            Item.shootSpeed = 7f;
            Item.mana = 0; // TODO: 改为消耗灵�?15
            Item.noMelee = true;
        }

        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient(ModContent.ItemType<XuanJinBar>(), 8);
            recipe.AddIngredient(ModContent.ItemType<RushouGold>(), 3);
            recipe.AddTile(TileID.Anvils);
            recipe.Register();
        }
    }
}
