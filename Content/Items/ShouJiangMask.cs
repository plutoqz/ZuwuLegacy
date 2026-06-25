using Terraria;using Terraria.ID;using Terraria.ModLoader;
namespace ZuwuLegacy.Content.Items
{
    public class ShouJiangMask:ModItem{public override void SetStaticDefaults(){Item.ResearchUnlockCount=1;}public override void SetDefaults(){Item.width=24;Item.height=22;Item.maxStack=1;Item.value=Item.buyPrice(1,0,0,0);Item.rare=ItemRarityID.Orange;Item.vanity=true;}}
}
