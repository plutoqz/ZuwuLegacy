using Terraria;using Terraria.ID;using Terraria.ModLoader;
namespace ZuwuLegacy.Content.Items
{
    public class ShouJiangSeal : ModItem
    {
        public override void SetStaticDefaults(){Item.ResearchUnlockCount=25;}
        public override void SetDefaults(){Item.width=20;Item.height=20;Item.maxStack=Item.CommonMaxStack;Item.value=Item.sellPrice(0,0,30,0);Item.rare=ItemRarityID.Green;}
    }
}
