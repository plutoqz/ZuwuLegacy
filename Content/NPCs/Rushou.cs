using Microsoft.Xna.Framework;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using ZuwuLegacy.Common.Systems;
using ZuwuLegacy.Content.Items;
using ZuwuLegacy.Content.Projectiles;

namespace ZuwuLegacy.Content.NPCs
{
    public class Rushou : ModNPC
    {
        // AI state: 0=chase, 1=axe attack prep, 2=shard scatter, 3=slam
        private const float ChaseSpeedP1 = 4f;
        private const float ChaseSpeedP2 = 5.5f;
        private const int AxeDamage = 45;
        private const int ShardDamage = 18;
        private const int SlamDamage = 30;

        private int State
        {
            get => (int)NPC.ai[0];
            set => NPC.ai[0] = value;
        }
        private int Timer
        {
            get => (int)NPC.ai[1];
            set => NPC.ai[1] = value;
        }
        private int AttackCD
        {
            get => (int)NPC.ai[2];
            set => NPC.ai[2] = value;
        }
        private bool Phase2 => NPC.life < NPC.lifeMax * 0.5f;

        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[NPC.type] = 4;
        }

        public override void SetDefaults()
        {
            NPC.width = 56;
            NPC.height = 82;
            NPC.damage = 30;
            NPC.defense = 10;
            NPC.lifeMax = 6000;
            NPC.knockBackResist = 0f;
            NPC.noGravity = true;
            NPC.noTileCollide = false;
            NPC.HitSound = SoundID.NPCHit4;
            NPC.DeathSound = SoundID.NPCDeath14;
            NPC.boss = true;
            NPC.value = 30000;
            NPC.aiStyle = -1;
            Music = MusicID.Boss2;
        }

        public override void AI()
        {
            Player player = Main.player[NPC.target];
            if (!player.active || player.dead)
            {
                NPC.TargetClosest();
                player = Main.player[NPC.target];
                if (!player.active || player.dead)
                {
                    NPC.velocity.Y -= 0.5f;
                    return;
                }
            }

            Timer--;
            if (AttackCD > 0) AttackCD--;

            float speed = Phase2 ? ChaseSpeedP2 : ChaseSpeedP1;

            switch (State)
            {
                case 0: // Chase
                    Chase(player, speed);
                    break;
                case 1: // Axe attack
                    AxeAttack(player);
                    break;
                case 2: // Shard scatter
                    ShardScatter(player);
                    break;
                case 3: // Ground slam
                    GroundSlam(player);
                    break;
            }
        }

        private void Chase(Player player, float speed)
        {
            // Move toward player
            Vector2 toPlayer = player.Center - NPC.Center;
            float distance = toPlayer.Length();
            if (distance > 40)
            {
                toPlayer.Normalize();
                NPC.velocity = Vector2.Lerp(NPC.velocity, toPlayer * speed, 0.05f);
            }

            // Pick next attack when cooldown expires
            if (AttackCD <= 0)
            {
                // Close range -> slam
                if (distance < 6 * 16 && Main.rand.NextBool(3))
                {
                    State = 3;
                    Timer = 40; // 0.67s charge
                    NPC.velocity = Vector2.Zero;
                    return;
                }

                // Axe attack or shard
                if (Main.rand.NextBool())
                {
                    State = 1;
                    Timer = 36; // 0.6s delay before axe
                    NPC.velocity = Vector2.Zero;
                }
                else
                {
                    State = 2;
                    Timer = 18; // 0.3s charge
                    NPC.velocity *= 0.3f;
                }
            }
        }

        private void AxeAttack(Player player)
        {
            if (Timer > 0)
            {
                Timer--;
                // Flash gold during charge
                if (Timer % 6 == 0)
                    Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.GoldCoin);
                return;
            }

            // Determine axe spawn direction (left or right upper)
            int dir = Main.rand.NextBool() ? -1 : 1;
            Vector2 spawnPos = player.Center + new Vector2(dir * 300, -250);
            Vector2 targetPos = player.Center + new Vector2(dir * 100, 200);

            Vector2 velocity = (targetPos - spawnPos);
            velocity.Normalize();
            velocity *= 10f;

            if (Main.netMode != NetmodeID.MultiplayerClient)
            {
                int proj = Projectile.NewProjectile(NPC.GetSource_FromAI(),
                    spawnPos, velocity, ModContent.ProjectileType<RushouAxe>(), AxeDamage, 4f);
                Main.projectile[proj].tileCollide = true;
            }

            // P2: 30% chance double axe
            if (Phase2 && Main.rand.NextFloat() < 0.3f)
            {
                int dir2 = -dir;
                Vector2 spawnPos2 = player.Center + new Vector2(dir2 * 300, -250);
                Vector2 targetPos2 = player.Center + new Vector2(dir2 * 100, 200);
                Vector2 velocity2 = (targetPos2 - spawnPos2);
                velocity2.Normalize();
                velocity2 *= 10f;

                if (Main.netMode != NetmodeID.MultiplayerClient)
                {
                    Projectile.NewProjectile(NPC.GetSource_FromAI(),
                        spawnPos2, velocity2, ModContent.ProjectileType<RushouAxe>(), AxeDamage, 4f);
                }
            }

            SoundEngine.PlaySound(SoundID.Item71, NPC.position);
            State = 0;
            AttackCD = Phase2 ? Main.rand.Next(180, 301) : Main.rand.Next(300, 421);
        }

        private void ShardScatter(Player player)
        {
            if (Timer > 0)
            {
                Timer--;
                return;
            }

            int count = Phase2 ? 7 : 5;
            float spread = 0.4f;
            Vector2 toPlayer = player.Center - NPC.Center;
            toPlayer.Normalize();

            for (int i = 0; i < count; i++)
            {
                float angle = (float)Math.Atan2(toPlayer.Y, toPlayer.X) + (i - count / 2) * spread;
                Vector2 velocity = new Vector2((float)Math.Cos(angle), (float)Math.Sin(angle)) * 7f;

                if (Main.netMode != NetmodeID.MultiplayerClient)
                {
                    Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center,
                        velocity, ModContent.ProjectileType<SealShardProjectile>(), ShardDamage, 3f);
                }
            }

            SoundEngine.PlaySound(SoundID.Item42, NPC.position);
            State = 0;
            AttackCD = Phase2 ? Main.rand.Next(150, 211) : Main.rand.Next(210, 271);
        }

        private void GroundSlam(Player player)
        {
            if (Timer > 0)
            {
                Timer--;
                if (Timer == 20) // Flash before slam
                {
                    for (int i = 0; i < 15; i++)
                        Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.GoldCoin);
                }
                return;
            }

            // AoE damage within 8 tiles
            float slamRadius = 8 * 16;
            if (Vector2.Distance(player.Center, NPC.Center) < slamRadius)
            {
                player.Hurt(Terraria.DataStructures.PlayerDeathReason.LegacyDefault(), SlamDamage, 0);
                player.AddBuff(BuffID.BrokenArmor, 240);
            }

            // Visual: expanding gold ring
            for (int i = 0; i < 30; i++)
            {
                Vector2 offset = Main.rand.NextVector2Circular(slamRadius, slamRadius);
                Dust.NewDust(NPC.Center + offset, 2, 2, DustID.GoldCoin);
            }

            SoundEngine.PlaySound(SoundID.Item70, NPC.position);
            State = 0;
            AttackCD = Phase2 ? Main.rand.Next(360, 481) : Main.rand.Next(480, 601);
        }

        public override void OnKill()
        {
            // Mark world flag
            if (!TangRelicWorld.downedRushou)
            {
                TangRelicWorld.downedRushou = true;
                if (Main.netMode == NetmodeID.Server)
                    NetMessage.SendData(MessageID.WorldData);
            }

            // Drop loot
            if (Main.netMode != NetmodeID.MultiplayerClient)
            {
                // 100% drops
                int goldCount = Main.rand.Next(15, 26);
                Item.NewItem(NPC.GetSource_Loot(), NPC.Hitbox,
                    ModContent.ItemType<RushouGold>(), goldCount);
                Item.NewItem(NPC.GetSource_Loot(), NPC.Hitbox,
                    ModContent.ItemType<RushouCore>(), 1);

                // 30% extra ore
                if (Main.rand.NextFloat() < 0.3f)
                {
                    int oreCount = Main.rand.Next(5, 11);
                    Item.NewItem(NPC.GetSource_Loot(), NPC.Hitbox,
                        ModContent.ItemType<XuanJinOreItem>(), oreCount);
                }

                // Mask 14%
                if (Main.rand.NextFloat() < 0.14f)
                    Item.NewItem(NPC.GetSource_Loot(), NPC.Hitbox,
                        ModContent.ItemType<RushouMask>(), 1);

                // Trophy 10%
                if (Main.rand.NextFloat() < 0.10f)
                    Item.NewItem(NPC.GetSource_Loot(), NPC.Hitbox,
                        ModContent.ItemType<RushouTrophy>(), 1);

                // Potions
                int potionCount = Main.rand.Next(5, 11);
                Item.NewItem(NPC.GetSource_Loot(), NPC.Hitbox,
                    ItemID.HealingPotion, potionCount);
            }
        }

        public override void FindFrame(int frameHeight)
        {
            NPC.frameCounter++;
            if (NPC.frameCounter >= 10)
            {
                NPC.frameCounter = 0;
                NPC.frame.Y = (NPC.frame.Y + frameHeight) % (4 * frameHeight);
            }
        }
    }
}
