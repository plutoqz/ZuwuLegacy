using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace ZuwuLegacy.Content.Projectiles
{
    /// <summary>句芒孢子——追踪弹幕，撞到玩家或方块爆炸生成毒�?/summary>
    public class ToxinSpore : ModProjectile
    {
        public override void SetStaticDefaults() { Main.projFrames[Type] = 1; }

        public override void SetDefaults()
        {
            Projectile.width = 12; Projectile.height = 12;
            Projectile.hostile = true; Projectile.friendly = false;
            Projectile.tileCollide = true;
            Projectile.timeLeft = 240; // 4 seconds
            Projectile.penetrate = 1;
            Projectile.damage = 20;
        }

        public override void AI()
        {
            Projectile.rotation += 0.1f;

            // Slow tracking toward nearest player
            Player p = Main.player[Player.FindClosest(Projectile.position, Projectile.width, Projectile.height)];
            if (p != null && p.active)
            {
                Vector2 toPlayer = p.Center - Projectile.Center;
                toPlayer.Normalize();
                Projectile.velocity = Vector2.Lerp(Projectile.velocity, toPlayer * 5f, 0.02f);
            }

            // Visual: spore dust
            if (Main.rand.NextBool(5))
                Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.GreenTorch);
        }

        public override void OnKill(int timeLeft)
        {
            // Explode into poison mist (3x3 area)
            for (int i = 0; i < 10; i++)
                Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.GreenTorch);
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            target.AddBuff(BuffID.Poisoned, 180);
        }
    }
}
