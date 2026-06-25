using Terraria;using Terraria.ID;using Terraria.ModLoader;
namespace ZuwuLegacy.Content.NPCs
{
    public class RelicGuardian : ModNPC
    {
        public override void SetStaticDefaults(){Main.npcFrameCount[NPC.type]=3;}
        public override void SetDefaults()
        {
            NPC.width=30;NPC.height=48;
            NPC.damage=22;NPC.defense=8;NPC.lifeMax=400;
            NPC.knockBackResist=0.4f;
            NPC.HitSound=SoundID.NPCHit4;NPC.DeathSound=SoundID.NPCDeath3;
            NPC.value=500;NPC.aiStyle=3;AIType=NPCID.Zombie;
        }
        public override void OnKill()
        {
            if(Main.rand.NextFloat()<0.5f)Item.NewItem(NPC.GetSource_Loot(),NPC.Hitbox,ModContent.ItemType<Content.Items.SealFragment>(),Main.rand.Next(1,3));
        }
    }
}
