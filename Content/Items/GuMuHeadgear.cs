using Terraria;using Terraria.ID;using Terraria.ModLoader;
namespace ZuwuLegacy.Content.Items
{
    [AutoloadEquip(EquipType.Head)]
    public class GuMuHeadgear : ModItem
    {
        public override void SetStaticDefaults(){Item.ResearchUnlockCount=1;}
        public override void SetDefaults(){Item.width=22;Item.height=18;Item.defense=4;Item.value=Item.sellPrice(0,0,70,0);Item.rare=ItemRarityID.Green;}
        public override void UpdateEquip(Player p){p.GetDamage(DamageClass.Magic)+=0.07f;}
        public override bool IsArmorSet(Item h,Item b,Item l)=>b.type==ModContent.ItemType<GuMuChestplate>()&&l.type==ModContent.ItemType<GuMuLeggings>();
        public override void UpdateArmorSet(Player p){p.setBonus="�?5秒自动回�?HP";p.GetModPlayer<GuMuSetBonusPlayer>().hasSet=true;}
        public override void AddRecipes(){Recipe r=CreateRecipe();r.AddIngredient(ModContent.ItemType<GuMuBar>(),8);r.AddIngredient(ModContent.ItemType<GouMangSprout>(),2);r.AddTile(TileID.Anvils);r.Register();}
    }
}
