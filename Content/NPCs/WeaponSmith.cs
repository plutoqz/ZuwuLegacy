using Terraria;using Terraria.ID;using Terraria.ModLoader;

namespace ZuwuLegacy.Content.NPCs
{
    [AutoloadHead]
    public class WeaponSmith : ModNPC
    {
        public override void SetStaticDefaults(){Main.npcFrameCount[NPC.type]=25;NPCID.Sets.ExtraFramesCount[NPC.type]=9;NPCID.Sets.DangerDetectRange[NPC.type]=700;}
        public override void SetDefaults(){NPC.townNPC=true;NPC.friendly=true;NPC.width=22;NPC.height=46;NPC.aiStyle=7;NPC.damage=0;NPC.defense=15;NPC.lifeMax=250;NPC.HitSound=SoundID.NPCHit1;NPC.DeathSound=SoundID.NPCDeath1;NPC.knockBackResist=0.5f;AnimationType=NPCID.ArmsDealer;}
        public override bool CanTownNPCSpawn(int n)=>true; // Any time after first enhancement
        public override string GetChat()=>"这金属……不是这个时代的。它有记忆。给我铁砧和锤子，我教你怎么让它变强�?;
        public override void SetupShop(Chest shop,ref int nextSlot)
        {
            // 初级强化�?always available; higher tiers in hardmode+
            shop.item[nextSlot++]=MakeItem(ItemID.StoneBlock,10,20*100);
            // TODO: 添加自定义强化石物品
        }
        private static Item MakeItem(int type,int stack,int price){Item i=new Item(type);i.stack=stack;i.shopCustomPrice=price;return i;}
    }
}
