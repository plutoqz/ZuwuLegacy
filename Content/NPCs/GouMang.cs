using Microsoft.Xna.Framework;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using ZuwuLegacy.Common.Systems;
using ZuwuLegacy.Content.Items;

namespace ZuwuLegacy.Content.NPCs
{
    public class GouMang : ModNPC
    {
        private const float SpeedP1 = 3.5f;
        private const float SpeedP2 = 4.5f;
        private bool Phase2 => NPC.life < NPC.lifeMax * 0.5f;

        private ref float State => ref NPC.ai[0];
        private ref float Timer => ref NPC.ai[1];
        private ref float AttackCD => ref NPC.ai[2];
        private ref float PoisonSpreadTimer => ref NPC.ai[3];

        public override void SetStaticDefaults() { Main.npcFrameCount[NPC.type] = 4; }

        public override void SetDefaults()
        {
            NPC.width = 52; NPC.height = 72;
            NPC.damage = 25; NPC.defense = 12;
            NPC.lifeMax = 8500;
            NPC.knockBackResist = 0f;
            NPC.noGravity = true; NPC.noTileCollide = false;
            NPC.HitSound = SoundID.NPCHit4;
            NPC.DeathSound = SoundID.NPCDeath14;
            NPC.boss = true; NPC.value = 40000;
            NPC.aiStyle = -1;
            Music = MusicID.Boss3;
        }

        public override void AI()
        {
            Player p = Main.player[NPC.target];
            if (!p.active || p.dead) { NPC.TargetClosest(); p = Main.player[NPC.target]; }
            if (!p.active || p.dead) { NPC.velocity.Y -= 0.5f; return; }

            Timer--;
            if (AttackCD > 0) AttackCD--;

            float spd = Phase2 ? SpeedP2 : SpeedP1;

            // Continuous poison drip: every 90 ticks, spawn 1 pool near NPC
            if (Main.netMode != NetmodeID.MultiplayerClient)
                PoisonDrip();

            // Wall edge poison spread in P2 after 30s
            if (Phase2)
            {
                PoisonSpreadTimer++;
                if (PoisonSpreadTimer > 1800) // 30 seconds
                    WallPoisonLeak();
            }

            StateMachine(p, spd);
        }

        private void PoisonDrip()
        {
            if (NPC.ai[0] != 0) return; // only during chase state
            // Use a static counter for drip timing
            if (Main.GameUpdateCount % 90 != 0) return;

            Vector2 pos = NPC.Center + new Vector2(Main.rand.NextFloat(-96, 96), Main.rand.NextFloat(-32, 48));
            // Place on ground
            pos.Y = FindGround(pos);
            if (Main.netMode != NetmodeID.MultiplayerClient)
                Projectile.NewProjectile(NPC.GetSource_FromAI(), pos, Vector2.Zero,
                    ModContent.ProjectileType<ToxinPool>(), 12, 0);
        }

        private void WallPoisonLeak()
        {
            if (Main.GameUpdateCount % 300 != 0) return; // every 5 seconds
            for (int i = 0; i < 2; i++)
            {
                float xOff = Main.rand.NextFloat(-16, 16);
                Vector2 pos = new Vector2(NPC.Center.X + Main.rand.NextFloat(-400, 400),
                    FindGround(NPC.Center + new Vector2(xOff, 200)));
                if (Main.netMode != NetmodeID.MultiplayerClient)
                    Projectile.NewProjectile(NPC.GetSource_FromAI(), pos, Vector2.Zero,
                        ModContent.ProjectileType<ToxinPool>(), 12, 0);
            }
        }

        private float FindGround(Vector2 pos)
        {
            for (int i = 0; i < 50; i++)
            {
                int y = (int)(pos.Y / 16) + i;
                Tile t = Framing.GetTileSafely((int)(pos.X / 16), y);
                if (t.HasTile && Main.tileSolid[t.TileType])
                    return (y - 1) * 16 + 8;
            }
            return pos.Y;
        }

        private void StateMachine(Player p, float spd)
        {
            switch ((int)State)
            {
                case 0: Chase(p, spd); break;
                case 1: VineWhip(p); break;
                case 2: SporeCloud(p); break;
                case 3: PoisonBurst(p); break;
            }
        }

        private void Chase(Player p, float spd)
        {
            // Keep mid-range distance
            Vector2 toP = p.Center - NPC.Center;
            float dist = toP.Length();
            float idealDist = 10 * 16;
            if (dist > idealDist + 40)
            {
                toP.Normalize();
                NPC.velocity = Vector2.Lerp(NPC.velocity, toP * spd, 0.04f);
            }
            else if (dist < idealDist - 40)
            {
                toP.Normalize();
                NPC.velocity = Vector2.Lerp(NPC.velocity, -toP * spd, 0.04f);
            }

            if (AttackCD <= 0)
            {
                float r = Main.rand.NextFloat();
                if (r < 0.45f) { State = 1; Timer = 20; }
                else if (r < 0.75f) { State = 2; Timer = 30; }
                else { State = 3; Timer = 40; }
                NPC.velocity = Vector2.Zero;
            }
        }

        private void VineWhip(Player p)
        {
            if (Timer > 0) { Timer--; return; }
            Vector2 dir = p.Center - NPC.Center;
            dir.Normalize();
            dir *= 18f;
            if (Main.netMode != NetmodeID.MultiplayerClient)
                Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, dir,
                    ModContent.ProjectileType<VineWhipProj>(), 25, 3f);
            SoundEngine.PlaySound(SoundID.Item153, NPC.position);
            State = 0;
            AttackCD = Phase2 ? Main.rand.Next(120, 181) : Main.rand.Next(180, 241);
        }

        private void SporeCloud(Player p)
        {
            if (Timer > 0) { Timer--; return; }
            int count = Phase2 ? 5 : 3;
            for (int i = 0; i < count; i++)
            {
                Vector2 vel = (p.Center - NPC.Center);
                vel.Normalize();
                vel = vel.RotatedByRandom(0.3f) * 5f;
                if (Main.netMode != NetmodeID.MultiplayerClient)
                    Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, vel,
                        ModContent.ProjectileType<ToxinSpore>(), 20, 0);
            }
            SoundEngine.PlaySound(SoundID.Item42, NPC.position);
            State = 0;
            AttackCD = Phase2 ? Main.rand.Next(240, 301) : Main.rand.Next(300, 421);
        }

        private void PoisonBurst(Player p)
        {
            if (Timer > 0) { Timer--; return; }
            int count = Phase2 ? Main.rand.Next(7, 9) : Main.rand.Next(5, 7);
            for (int i = 0; i < count; i++)
            {
                Vector2 pos = NPC.Center + new Vector2(Main.rand.NextFloat(-160, 160), Main.rand.NextFloat(-32, 48));
                pos.Y = FindGround(pos);
                if (Main.netMode != NetmodeID.MultiplayerClient)
                    Projectile.NewProjectile(NPC.GetSource_FromAI(), pos, Vector2.Zero,
                        ModContent.ProjectileType<ToxinPool>(), 12, 0);
            }
            SoundEngine.PlaySound(SoundID.Item17, NPC.position);
            State = 0;
            AttackCD = Phase2 ? Main.rand.Next(300, 361) : Main.rand.Next(360, 481);
        }

        public override void OnKill()
        {
            TangRelicWorld.downedGouMang = true;
            if (Main.netMode != NetmodeID.MultiplayerClient)
            {
                Item.NewItem(NPC.GetSource_Loot(), NPC.Hitbox,
                    ModContent.ItemType<GouMangSprout>(), Main.rand.Next(20, 31));
                Item.NewItem(NPC.GetSource_Loot(), NPC.Hitbox,
                    ModContent.ItemType<GouMangCore>(), 1);
                if (Main.rand.NextFloat() < 0.3f)
                    Item.NewItem(NPC.GetSource_Loot(), NPC.Hitbox,
                        ModContent.ItemType<GuMuCrystalItem>(), Main.rand.Next(5, 11));
                if (Main.rand.NextFloat() < 0.14f)
                    Item.NewItem(NPC.GetSource_Loot(), NPC.Hitbox,
                        ModContent.ItemType<GouMangMask>(), 1);
                if (Main.rand.NextFloat() < 0.10f)
                    Item.NewItem(NPC.GetSource_Loot(), NPC.Hitbox,
                        ModContent.ItemType<GouMangTrophy>(), 1);
                Item.NewItem(NPC.GetSource_Loot(), NPC.Hitbox,
                    ItemID.HealingPotion, Main.rand.Next(5, 11));
            }
        }

        public override void FindFrame(int fh)
        {
            NPC.frameCounter++;
            if (NPC.frameCounter >= 10)
            {
                NPC.frameCounter = 0;
                NPC.frame.Y = (NPC.frame.Y + fh) % (4 * fh);
            }
        }
    }
}
