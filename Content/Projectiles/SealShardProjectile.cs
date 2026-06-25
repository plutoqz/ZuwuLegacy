using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace ZuwuLegacy.Content.Projectiles
{
    public class SealShardProjectile : ModProjectile
    {
        public override void SetDefaults()
        {
            Projectile.width = 10;
            Projectile.height = 10;
            Projectile.aiStyle = 0; // Custom AI
            Projectile.friendly = false;
            Projectile.hostile = true;
            Projectile.DamageType = DamageClass.Default;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 180; // 3 seconds at 60 FPS
            Projectile.ignoreWater = true;
            Projectile.tileCollide = true;
        }

        public override void AI()
        {
            // Simple straight-line projectile with rotation
            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;

            // Emit golden dust trail
            if (Main.rand.NextBool(3))
            {
                Dust dust = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height,
                    DustID.GoldCoin, 0f, 0f, 100, default, 0.8f);
                dust.noGravity = true;
                dust.velocity *= 0.5f;
            }

            // Slow down slightly over time
            Projectile.velocity *= 0.995f;
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            // Small knockback on hit
            target.velocity += (target.Center - Projectile.Center).SafeNormalize(Vector2.Zero) * 2f;
        }
    }
}

