using Terraria;using Terraria.ID;using Terraria.ModLoader;
using ZuwuLegacy.Content.Items;

namespace ZuwuLegacy.Content.NPCs
{
    [AutoloadHead]
    public class SkillMaster : ModNPC
    {
        public override void SetStaticDefaults(){Main.npcFrameCount[NPC.type]=25;NPCID.Sets.ExtraFramesCount[NPC.type]=9;NPCID.Sets.DangerDetectRange[NPC.type]=700;}
        public override void SetDefaults(){NPC.townNPC=true;NPC.friendly=true;NPC.width=22;NPC.height=46;NPC.aiStyle=7;NPC.damage=0;NPC.defense=15;NPC.lifeMax=250;NPC.HitSound=SoundID.NPCHit1;NPC.DeathSound=SoundID.NPCDeath1;NPC.knockBackResist=0.5f;AnimationType=NPCID.Wizard;}
        public override bool CanTownNPCSpawn(int n)=>Main.LocalPlayer.HasItem(ModContent.ItemType<RushouCore>());
        public override string GetChat()=>"我感受到了——你身上那枚核心里的战斗记忆。给我时间，我能把那份力量变成你能用的东西。不过……天下没有免费的午餐�?;
        public override void SetupShop(Chest shop,ref int nextSlot)
        {
            // Skills are learned by consuming 祖巫之核 in shop interface
            shop.item[nextSlot++]=MakeItem(ModContent.ItemType<XuanJinSword>(),1,5*100*100); // placeholder: represents a skill
        }
        private static Item MakeItem(int type,int stack,int price){Item i=new Item(type);i.stack=stack;i.shopCustomPrice=price;return i;}
    }
}
