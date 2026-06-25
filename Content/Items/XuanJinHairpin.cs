using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace ZuwuLegacy.Content.Items
{
    [AutoloadEquip(EquipType.Head)]
    public class XuanJinHairpin : ModItem
    {
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 1;
        }

        public override void SetDefaults()
        {
            Item.width = 20;
            Item.height = 24;
            Item.defense = 3;
            Item.value = Item.sellPrice(silver: 60);
            Item.rare = ItemRarityID.Green;
        }

        public override void UpdateEquip(Player player)
        {
            // TODO: 改为 SealDamageClass
            player.GetDamage(DamageClass.Magic) += 0.05f;
        }

        public override bool IsArmorSet(Item head, Item body, Item legs)
        {
            return body.type == ModContent.ItemType<XuanJinChestplate>()
                && legs.type == ModContent.ItemType<XuanJinGreaves>();
        }

        public override void UpdateArmorSet(Player player)
        {
            player.setBonus = "攻击命中�?5% 概率触发"金锋"，下次攻击伤�?+30%";
            player.GetModPlayer<XuanJinSetBonusPlayer>().hasSetBonus = true;
        }

        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient(ModContent.ItemType<XuanJinBar>(), 8);
            recipe.AddIngredient(ModContent.ItemType<RushouGold>(), 2);
            recipe.AddTile(TileID.Anvils);
            recipe.Register();
        }
    }
}
