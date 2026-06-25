using Terraria;using Terraria.ID;using Terraria.ModLoader;
using ZuwuLegacy.Common.Systems;using ZuwuLegacy.Content.Items;

namespace ZuwuLegacy.Content.NPCs
{
    [AutoloadHead]
    public class WanderingMerchant : ModNPC
    {
        public override void SetStaticDefaults(){Main.npcFrameCount[NPC.type]=25;NPCID.Sets.ExtraFramesCount[NPC.type]=9;NPCID.Sets.DangerDetectRange[NPC.type]=700;}
        public override void SetDefaults(){NPC.townNPC=true;NPC.friendly=true;NPC.width=22;NPC.height=46;NPC.aiStyle=7;NPC.damage=0;NPC.defense=15;NPC.lifeMax=250;NPC.HitSound=SoundID.NPCHit1;NPC.DeathSound=SoundID.NPCDeath1;NPC.knockBackResist=0.5f;AnimationType=NPCID.Merchant;}
        public override bool CanTownNPCSpawn(int n)=>TangRelicWorld.downedRushou;
        public override string GetChat()=>"嘿！听说你挖出了古代遗迹？让我看看你的货——哦不，我是说，我这里有货�?;
        public override void SetupShop(Chest shop,ref int nextSlot)
        {
            shop.item[nextSlot++]=MakeItem(ModContent.ItemType<SealFragment>(),3,50*100);
            shop.item[nextSlot++]=MakeItem(ModContent.ItemType<XuanJinOreItem>(),3,30*100);
            shop.item[nextSlot++]=MakeItem(ModContent.ItemType<RushouSummon>(),1,50*100);
            if(TangRelicWorld.downedGouMang)
            {
                shop.item[nextSlot++]=MakeItem(ModContent.ItemType<GuMuCrystalItem>(),3,40*100);
                shop.item[nextSlot++]=MakeItem(ModContent.ItemType<GouMangSprout>(),1,75*100);
            }
            shop.item[nextSlot++]=MakeItem(ItemID.HealingPotion,5,10*100);
            shop.item[nextSlot++]=MakeItem(ItemID.WoodenArrow,100,5*100);
        }
        private static Item MakeItem(int type,int stack,int price)
        {
            Item i=new Item(type);i.stack=stack;i.shopCustomPrice=price;return i;
        }
    }
}
