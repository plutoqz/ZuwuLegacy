using Microsoft.Xna.Framework;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ZuwuLegacy.Common.Systems;
using ZuwuLegacy.Content.Items;
using ZuwuLegacy.Content.Projectiles;

namespace ZuwuLegacy.Content.NPCs
{
    public class PrologueBoss : ModNPC
    {
        // AI state constants
        private const int StateChase = 0;
        private const int StateChargeUp = 1;
        private const int StateDashing = 2;
        private const int StateGroundSlamRise = 3;
        private const int StateGroundSlamFall = 4;
        private const int StateSpawnDelay = 5;

        // Timing constants (in ticks, 60 ticks = 1 second)
        private const int SpawnDelayTicks = 120;
        private const int ChargeUpTicks = 30;
        private const float DashSpeed = 15f;
        private const int DashMaxTicks = 30;
        private const float ChaseSpeedP1 = 4f;
        private const float ChaseSpeedP2 = 5f;
        private const int LeashDistance = 40 * 16;
        private const int HealRate = 20;
        private const int GroundSlamRiseTicks = 48;
        private const float ShardSpeed = 8f;
        private const int ShardCount = 3;
        private const float ShardSpread = 0.3f;

        // Cooldown ranges (ticks)
        private int ChargeCD_P1() => Main.rand.Next(180, 241);
        private int ChargeCD_P2() => Main.rand.Next(150, 211);
        private int ShardCD_P1() => Main.rand.Next(300, 361);
        private int ShardCD_P2() => Main.rand.Next(255, 306);
        private const int GroundSlamCD = 480;

        // Dash tracking
        private Vector2 _dashStartPos;

        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[NPC.type] = 4; // Idle/Move1/Move2/Attack
        }

        public override void SetDefaults()
        {
            NPC.width = 36;
            NPC.height = 60;
            NPC.damage = 20;
            NPC.defense = 8;
            NPC.lifeMax = 3500;
            NPC.knockBackResist = 0f;
            NPC.noGravity = true;
            NPC.noTileCollide = false;
            NPC.HitSound = SoundID.NPCHit4;
            NPC.DeathSound = SoundID.NPCDeath14;
            NPC.boss = true;
            NPC.value = 20000;
            NPC.aiStyle = -1;
            Music = MusicID.Boss3;
        }

        public override void AI()
        {
            // === State: Spawn Delay ===
            if (NPC.ai[0] == StateSpawnDelay)
            {
                NPC.ai[1]++;
                NPC.velocity = Vector2.Zero;
                NPC.dontTakeDamage = true;

                if (Main.rand.NextBool(2))
                {
                    Dust dust = Dust.NewDustDirect(NPC.position, NPC.width, NPC.height,
                        DustID.GoldCoin, 0f, 0f, 100, default, 1.2f);
                    dust.noGravity = true;
                    dust.velocity *= 0.3f;
                }

                if (NPC.ai[1] >= SpawnDelayTicks)
                {
                    NPC.ai[0] = StateChase;
                    NPC.ai[1] = 0;
                    NPC.dontTakeDamage = false;
                }
                return;
            }

            // === Find target ===
            NPC.TargetClosest(false);
            Player player = Main.player[NPC.target];

            if (player == null || !player.active || player.dead)
            {
                NPC.TargetClosest(false);
                player = Main.player[NPC.target];
                if (player == null || !player.active || player.dead)
                {
                    NPC.velocity.Y -= 0.5f;
                    return;
                }
            }

            // === Leash check ===
            float originX = NPC.ai[2];
            float originY = NPC.ai[3];
            float playerDistFromOrigin = Vector2.Distance(player.Center, new Vector2(originX, originY));

            if (playerDistFromOrigin > LeashDistance && NPC.life < NPC.lifeMax)
            {
                NPC.life = Math.Min(NPC.life + HealRate, NPC.lifeMax);

                Vector2 toOrigin = new Vector2(originX, originY) - NPC.Center;
                if (toOrigin.Length() > 16f)
                {
                    toOrigin.Normalize();
                    NPC.velocity = Vector2.Lerp(NPC.velocity, toOrigin * 3f, 0.05f);
                }
                else
                {
                    NPC.velocity *= 0.9f;
                }

                NPC.localAI[0] = 60;
                NPC.localAI[1] = 120;
                NPC.localAI[2] = 240;
                NPC.ai[0] = StateChase;
                NPC.ai[1] = 0;
                NPC.noTileCollide = false;
                return;
            }

            // === Phase check (by HP) ===
            bool isExpert = Main.expertMode;
            bool isP2 = NPC.life < NPC.lifeMax * 0.5f;
            float moveSpeed = isP2 ? ChaseSpeedP2 : ChaseSpeedP1;

            // === State machine ===
            switch ((int)NPC.ai[0])
            {
                case StateChase:
                    DoChase(player, moveSpeed, isP2, isExpert);
                    break;
                case StateChargeUp:
                    DoChargeUp(player, isP2);
                    break;
                case StateDashing:
                    DoDashing();
                    break;
                case StateGroundSlamRise:
                    DoGroundSlamRise();
                    break;
                case StateGroundSlamFall:
                    DoGroundSlamFall();
                    break;
            }
        }

        private void DoChase(Player player, float moveSpeed, bool isP2, bool isExpert)
        {
            Vector2 toPlayer = player.Center - NPC.Center;
            float distance = toPlayer.Length();

            if (distance > 32f)
            {
                toPlayer.Normalize();
                NPC.velocity = Vector2.Lerp(NPC.velocity, toPlayer * moveSpeed, 0.08f);
            }
            else
            {
                NPC.velocity *= 0.95f;
            }

            NPC.noTileCollide = false;
            NPC.direction = (player.Center.X > NPC.Center.X) ? 1 : -1;

            // Decrement cooldowns
            NPC.localAI[0]--;
            NPC.localAI[1]--;
            NPC.localAI[2]--;

            // Trigger charge attack
            if (NPC.localAI[0] <= 0)
            {
                NPC.ai[0] = StateChargeUp;
                NPC.ai[1] = 0;
                NPC.localAI[0] = isP2 ? ChargeCD_P2() : ChargeCD_P1();
                return;
            }

            // Trigger shard attack
            if (NPC.localAI[1] <= 0)
            {
                FireShardScatter(player);
                NPC.localAI[1] = isP2 ? ShardCD_P2() : ShardCD_P1();
            }

            // Trigger ground slam (Expert P2 only)
            if (isExpert && isP2 && NPC.localAI[2] <= 0)
            {
                NPC.ai[0] = StateGroundSlamRise;
                NPC.ai[1] = 0;
                NPC.localAI[2] = GroundSlamCD;
                return;
            }
        }

        private void DoChargeUp(Player player, bool isP2)
        {
            NPC.ai[1]++;

            NPC.velocity *= 0.9f;

            if (Main.rand.NextBool(2))
            {
                Vector2 dir = (player.Center - NPC.Center).SafeNormalize(Vector2.Zero);
                Dust dust = Dust.NewDustDirect(NPC.position, NPC.width, NPC.height,
                    DustID.GoldCoin, 0f, 0f, 100, default, 1.5f);
                dust.noGravity = true;
                dust.velocity = dir * 3f;
            }

            NPC.direction = (player.Center.X > NPC.Center.X) ? 1 : -1;

            if (NPC.ai[1] >= ChargeUpTicks)
            {
                Vector2 dashDir = (player.Center - NPC.Center).SafeNormalize(Vector2.UnitX);
                NPC.ai[0] = StateDashing;
                NPC.ai[1] = 0;
                NPC.velocity = dashDir * DashSpeed;
                _dashStartPos = NPC.Center;
                NPC.noTileCollide = true;

                SoundEngine.PlaySound(SoundID.Item71, NPC.Center);
            }
        }

        private void DoDashing()
        {
            NPC.ai[1]++;

            Dust dust = Dust.NewDustDirect(NPC.position, NPC.width, NPC.height,
                DustID.GoldFlame, 0f, 0f, 100, default, 1.8f);
            dust.noGravity = true;
            dust.velocity *= 0.1f;

            float distTraveled = Vector2.Distance(NPC.Center, _dashStartPos);

            if (NPC.ai[1] >= DashMaxTicks || distTraveled >= 12 * 16)
            {
                NPC.ai[0] = StateChase;
                NPC.ai[1] = 0;
                NPC.noTileCollide = false;
                NPC.velocity *= 0.3f;

                // Impact dust
                for (int i = 0; i < 10; i++)
                {
                    Dust d = Dust.NewDustDirect(NPC.position, NPC.width, NPC.height,
                        DustID.Stone, 0f, 0f, 100, default, 1.2f);
                    d.velocity *= 4f;
                    d.noGravity = true;
                }
            }
            else
            {
                NPC.velocity *= 0.97f;
            }
        }

        private void DoGroundSlamRise()
        {
            NPC.ai[1]++;
            NPC.velocity = Vector2.Lerp(NPC.velocity, new Vector2(0, -6f), 0.15f);
            NPC.noTileCollide = true;

            if (Main.rand.NextBool())
            {
                Dust dust = Dust.NewDustDirect(NPC.position, NPC.width, NPC.height,
                    DustID.Dirt, 0f, 0f, 100, default, 1f);
                dust.noGravity = true;
            }

            if (NPC.ai[1] >= GroundSlamRiseTicks)
            {
                NPC.ai[0] = StateGroundSlamFall;
                NPC.ai[1] = 0;
                NPC.velocity = new Vector2(0, 18f);
                SoundEngine.PlaySound(SoundID.Item70, NPC.Center);
            }
        }

        private void DoGroundSlamFall()
        {
            NPC.ai[1]++;
            NPC.noTileCollide = false; // Re-enable collision so we hit the ground

            NPC.velocity.Y += 0.5f; // Accelerate downward

            if (NPC.collideY && NPC.ai[1] > 10) // Allow a few frames of fall before checking
            {
                SpawnGroundCracks();
                NPC.ai[0] = StateChase;
                NPC.ai[1] = 0;

                for (int i = 0; i < 30; i++)
                {
                    Dust d = Dust.NewDustDirect(NPC.position, NPC.width, NPC.height + 4,
                        DustID.Dirt, 0f, 0f, 100, default, 1.5f);
                    d.velocity = new Vector2(Main.rand.NextFloat(-5f, 5f), Main.rand.NextFloat(-8f, 0f));
                    d.noGravity = false;
                }
                SoundEngine.PlaySound(SoundID.Item14, NPC.Center);
            }

            if (NPC.ai[1] > 90) // Safety timeout
            {
                SpawnGroundCracks();
                NPC.ai[0] = StateChase;
                NPC.ai[1] = 0;
                NPC.noTileCollide = false;
            }
        }

        private void SpawnGroundCracks()
        {
            for (int i = 0; i < 4; i++)
            {
                float angle = (i * MathHelper.PiOver2) + MathHelper.PiOver4;
                Vector2 velocity = new Vector2((float)Math.Cos(angle), (float)Math.Sin(angle)) * 6f;

                int projType = ModContent.ProjectileType<SealShardProjectile>();
                int damage = NPC.damage / 2;
                Projectile.NewProjectile(
                    NPC.GetSource_FromAI(),
                    NPC.Bottom + new Vector2(0, 4),
                    velocity,
                    projType,
                    damage,
                    2f,
                    Main.myPlayer);
            }
        }

        private void FireShardScatter(Player player)
        {
            Vector2 toPlayer = (player.Center - NPC.Center).SafeNormalize(Vector2.UnitY);

            for (int i = 0; i < ShardCount; i++)
            {
                float angleOffset = (i - (ShardCount - 1) / 2f) * ShardSpread;
                Vector2 velocity = toPlayer.RotatedBy(angleOffset) * ShardSpeed;

                int projType = ModContent.ProjectileType<SealShardProjectile>();
                int damage = NPC.damage;
                Projectile.NewProjectile(
                    NPC.GetSource_FromAI(),
                    NPC.Center,
                    velocity,
                    projType,
                    damage,
                    2f,
                    Main.myPlayer);
            }

            SoundEngine.PlaySound(SoundID.Item17, NPC.Center);
        }

        public override void OnKill()
        {
            TangRelicWorld.downedPrologueBoss = true;
            Main.NewText(Language.GetTextValue("Mods.ZuwuLegacy.Misc.PrologueBossDefeat"), 255, 200, 50);

            // --- Loot drops ---
            var source = NPC.GetSource_Death();

            // SealFragment: 8-15, 100% (Classic: ¡Á0.7 rounded down)
            int sealCount = Main.rand.Next(8, 16);
            if (!Main.expertMode)
                sealCount = (int)(sealCount * 0.7f);
            if (sealCount > 0)
                Item.NewItem(source, NPC.getRect(), ModContent.ItemType<Items.SealFragment>(), sealCount);

            // Lesser Healing Potion: 5-10, 100%
            int potionCount = Main.rand.Next(5, 11);
            if (!Main.expertMode)
                potionCount = (int)(potionCount * 0.7f);
            if (potionCount > 0)
                Item.NewItem(source, NPC.getRect(), ItemID.LesserHealingPotion, potionCount);

            // RelicPrologueMask: 1, 14%
            if (Main.rand.NextFloat() < 0.14f)
                Item.NewItem(source, NPC.getRect(), ModContent.ItemType<Items.RelicPrologueMask>());

            // Gold is handled automatically by NPC.value (2G base)

            // --- Visual effects ---
            for (int i = 0; i < 40; i++)
            {
                Dust dust = Dust.NewDustDirect(NPC.position, NPC.width, NPC.height,
                    DustID.GoldCoin, 0f, 0f, 100, default, 1.5f);
                dust.noGravity = true;
                dust.velocity *= 6f;
            }
            SoundEngine.PlaySound(SoundID.NPCDeath52, NPC.Center);
        }

        public override void ModifyNPCLoot(NPCLoot npcLoot)
        {
            // Drops are handled in the loot system;
            // SealFragment quantity logic is in Content/Items/SealFragment.cs
            // or via direct Item.NewItem in BossLootDrop override
        }

        public override bool CheckActive()
        {
            return false; // Never despawn
        }

        public override bool CanHitPlayer(Player target, ref int cooldownSlot)
        {
            return (int)NPC.ai[0] != StateSpawnDelay;
        }

        public override bool? CanBeHitByItem(Player player, Item item)
        {
            return (int)NPC.ai[0] != StateSpawnDelay ? null : false;
        }

        public override bool? CanBeHitByProjectile(Projectile projectile)
        {
            return (int)NPC.ai[0] != StateSpawnDelay ? null : false;
        }
    }
}

