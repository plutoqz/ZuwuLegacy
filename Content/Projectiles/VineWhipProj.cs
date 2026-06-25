using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace ZuwuLegacy.Content.Projectiles
{
    /// <summary>句芒藤蔓鞭击——快速延�?收回，命中减�?/summary>
    public class VineWhipProj : ModProjectile
    {
        private bool returning;

        public override void SetStaticDefaults() { Main.projFrames[Type] = 1; }

        public override void SetDefaults()
        {
            Projectile.width = 8; Projectile.height = 8;
            Projectile.hostile = true; Projectile.friendly = false;
            Projectile.tileCollide = true;
            Projectile.timeLeft = 40;
            Projectile.penetrate = 1;
            Projectile.damage = 25;
            Projectile.extraUpdates = 1;
        }

        public override void AI()
        {
            if (!returning && Projectile.timeLeft < 15)
            {
                returning = true;
                Projectile.velocity = -Projectile.velocity * 0.5f;
            }
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            target.AddBuff(BuffID.Slow, 90); // 1.5s slow
        }
    }
}
