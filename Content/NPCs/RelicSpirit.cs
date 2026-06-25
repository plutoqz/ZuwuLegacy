using Terraria;using Terraria.ID;using Terraria.Localization;using Terraria.ModLoader;
using ZuwuLegacy.Common.Systems;

namespace ZuwuLegacy.Content.NPCs
{
    [AutoloadHead]
    public class RelicSpirit : ModNPC
    {
        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[NPC.type]=25;
            NPCID.Sets.ExtraFramesCount[NPC.type]=9;
            NPCID.Sets.AttackFrameCount[NPC.type]=4;
            NPCID.Sets.DangerDetectRange[NPC.type]=700;
            NPCID.Sets.HatOffsetY[NPC.type]=2;
        }
        public override void SetDefaults()
        {
            NPC.townNPC=true;NPC.friendly=true;
            NPC.width=22;NPC.height=46;
            NPC.aiStyle=7;NPC.damage=0;NPC.defense=15;NPC.lifeMax=250;
            NPC.HitSound=SoundID.NPCHit1;NPC.DeathSound=SoundID.NPCDeath1;
            NPC.knockBackResist=0.5f;
            AnimationType=NPCID.Guide;
        }
        public override bool CanTownNPCSpawn(int numTownNPCs)=>TangRelicWorld.downedPrologueBoss;
        public override string GetChat()
        {
            if(TangRelicWorld.downedShouJiang)return "守将被击败……第一章结束了。肉山之后，封印会加速松动。做好准备�?;
            if(TangRelicWorld.downedGouMang)return "句芒的藤蔓曾经是封印的一部分……缠绕着什么。我不记得了。记忆和封印一起碎掉了�?;
            if(TangRelicWorld.downedRushou)return "金之祖巫蓐收……你能击败他，就有足够的力量。还有十一个——但不会一口气全来的�?;
            return "你打开的……是一个封印。不是普通的封印——是十二道锁链中最浅的一道。我叫……不记得了。叫我残魂就好�?;
        }
        public override void SetChatButtons(ref string button,ref string button2){button="询问";}
        public override void OnChatButtonClicked(bool firstButton,ref string shopName)
        {
            string msg=TangRelicWorld.downedRushou
                ?"金之祖巫蓐收已被击败。下一个是木之祖巫句芒——在更深处的木系遗迹中�?
                :"金之祖巫蓐收在玄金矿脉附近。用封印残片和玄金锭在祭坛处合成召唤物�?;
            Main.npcChatText=msg;
        }
    }
}
