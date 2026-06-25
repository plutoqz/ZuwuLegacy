using Microsoft.Xna.Framework;
using Terraria;using Terraria.Audio;using Terraria.ID;using Terraria.ModLoader;
using ZuwuLegacy.Common.Systems;using ZuwuLegacy.Content.Items;

namespace ZuwuLegacy.Content.NPCs
{
    public class ShouJiang : ModNPC
    {
        private const float SpdP1=4.5f,SpdP2=5.5f;
        private bool P2=>NPC.life<NPC.lifeMax*0.4f;
        private ref float St=>ref NPC.ai[0];private ref float Tm=>ref NPC.ai[1];private ref float CD=>ref NPC.ai[2];private ref float SumCD=>ref NPC.ai[3];

        public override void SetStaticDefaults(){Main.npcFrameCount[NPC.type]=4;}
        public override void SetDefaults()
        {
            NPC.width=60;NPC.height=80;NPC.damage=30;NPC.defense=14;NPC.lifeMax=12000;
            NPC.knockBackResist=0f;NPC.noGravity=false;NPC.noTileCollide=false;
            NPC.HitSound=SoundID.NPCHit4;NPC.DeathSound=SoundID.NPCDeath14;
            NPC.boss=true;NPC.value=50000;NPC.aiStyle=-1;Music=MusicID.Boss2;
        }
        public override void AI()
        {
            Player p=Main.player[NPC.target];
            if(!p.active||p.dead){NPC.TargetClosest();p=Main.player[NPC.target];if(!p.active||p.dead){NPC.velocity.Y-=0.5f;return;}}
            Tm--;if(CD>0)CD--;if(SumCD>0)SumCD--;
            float spd=P2?SpdP2:SpdP1;
            switch((int)St)
            {
                case 0:Chase(p,spd);break;
                case 1:Sweep(p);break;
                case 2:SealBarrier(p);break;
                case 3:Charge(p);break;
            }
            // Summon guards every 20s
            if(SumCD<=0&&Main.netMode!=NetmodeID.MultiplayerClient){NPC.NewNPC(NPC.GetSource_FromAI(),(int)NPC.Center.X-200,(int)NPC.Center.Y,ModContent.NPCType<RelicGuardian>());NPC.NewNPC(NPC.GetSource_FromAI(),(int)NPC.Center.X+200,(int)NPC.Center.Y,ModContent.NPCType<RelicGuardian>());SumCD=1200;SoundEngine.PlaySound(SoundID.Item37,NPC.position);}
        }
        private void Chase(Player p,float spd)
        {
            Vector2 d=p.Center-NPC.Center;if(d.Length()>40){d.Normalize();NPC.velocity=Vector2.Lerp(NPC.velocity,d*spd,0.05f);}
            if(CD<=0){float r=Main.rand.NextFloat();if(r<0.4f){St=1;Tm=24;}else if(r<0.7f){St=2;Tm=36;}else{St=3;Tm=30;}NPC.velocity=Vector2.Zero;}
        }
        private void Sweep(Player p)
        {
            if(Tm>0){Tm--;return;}
            float dist=Vector2.Distance(p.Center,NPC.Center);if(dist<7*16){p.Hurt(Terraria.DataStructures.PlayerDeathReason.LegacyDefault(),30,0);p.velocity+=new Vector2(p.Center.X>NPC.Center.X?10:-10,-4);}
            SoundEngine.PlaySound(SoundID.Item1,NPC.position);St=0;CD=P2?Main.rand.Next(120,181):Main.rand.Next(180,241);
        }
        private void SealBarrier(Player p)
        {
            if(Tm>0){Tm--;return;}
            // Create constraining zone around player
            Vector2 ctr=p.Center;int size=P2?4:6;
            for(int x=-size;x<=size;x++)for(int y=-size;y<=size;y++)
            {if(x==-size||x==size||y==-size||y==size)Dust.NewDust(ctr+new Vector2(x*16,y*16),8,8,DustID.GoldFlame);}
            // Damage if player tries to leave
            float dist=Vector2.Distance(p.Center,ctr);if(dist>size*16-8){p.Hurt(Terraria.DataStructures.PlayerDeathReason.LegacyDefault(),8,0);p.velocity=-p.velocity*0.5f;}
            // Barrier lasts 6s
            if(Tm<=-360){St=0;CD=P2?Main.rand.Next(600,721):Main.rand.Next(720,901);}else Tm--;
        }
        private void Charge(Player p)
        {
            if(Tm>0){Tm--;NPC.velocity=Vector2.Zero;return;}
            Vector2 d=p.Center-NPC.Center;d.Normalize();NPC.velocity=d*14f;
            if(NPC.collideX||NPC.collideY){NPC.velocity=Vector2.Zero;St=0;CD=P2?Main.rand.Next(360,481):Main.rand.Next(480,601);}
        }
        public override void OnKill()
        {
            TangRelicWorld.downedShouJiang=true;
            if(Main.netMode!=NetmodeID.MultiplayerClient)
            {
                Item.NewItem(NPC.GetSource_Loot(),NPC.Hitbox,ModContent.ItemType<ShouJiangSeal>(),Main.rand.Next(25,36));
                Item.NewItem(NPC.GetSource_Loot(),NPC.Hitbox,ModContent.ItemType<SealFragment>(),Main.rand.Next(5,11));
                if(Main.rand.NextFloat()<0.25f)Item.NewItem(NPC.GetSource_Loot(),NPC.Hitbox,ModContent.ItemType<ShouJiangBlade>(),1);
                if(Main.rand.NextFloat()<0.14f)Item.NewItem(NPC.GetSource_Loot(),NPC.Hitbox,ModContent.ItemType<ShouJiangMask>(),1);
                if(Main.rand.NextFloat()<0.10f)Item.NewItem(NPC.GetSource_Loot(),NPC.Hitbox,ModContent.ItemType<ShouJiangTrophy>(),1);
                Item.NewItem(NPC.GetSource_Loot(),NPC.Hitbox,ItemID.GreaterHealingPotion,Main.rand.Next(5,11));
            }
        }
        public override void FindFrame(int fh){NPC.frameCounter++;if(NPC.frameCounter>=10){NPC.frameCounter=0;NPC.frame.Y=(NPC.frame.Y+fh)%(4*fh);}}
    }
}
