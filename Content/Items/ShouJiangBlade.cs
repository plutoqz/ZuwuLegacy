using Terraria;using Terraria.ID;using Terraria.ModLoader;
namespace ZuwuLegacy.Content.Items
{
    public class ShouJiangBlade : ModItem
    {
        public override void SetStaticDefaults(){Item.ResearchUnlockCount=1;}
        public override void SetDefaults()
        {
            Item.damage=32;Item.DamageType=DamageClass.Melee;
            Item.width=44;Item.height=44;
            Item.useTime=22;Item.useAnimation=22;
            Item.useStyle=ItemUseStyleID.Swing;
            Item.knockBack=6f;Item.crit=8;
            Item.value=Item.sellPrice(0,1,50,0);Item.rare=ItemRarityID.Orange;
            Item.UseSound=SoundID.Item1;Item.autoReuse=true;
        }
    }
}
