using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace ZuwuLegacy.Content.Projectiles
{
    /// <summary>句芒毒液池——贴地持续伤害区域，持续 8 �?/summary>
    public class ToxinPool : ModProjectile
    {
        public override void SetStaticDefaults() { Main.projFrames[Type] = 1; }

        public override void SetDefaults()
        {
            Projectile.width = 16; Projectile.height = 6;
            Projectile.hostile = true; Projectile.friendly = false;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 480; // 8 seconds
            Projectile.penetrate = -1;
            Projectile.damage = 12;
        }

        public override void AI()
        {
            Projectile.velocity = Vector2.Zero;
            // Green glow dust
            if (Main.rand.NextBool(3))
                Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.GreenTorch);
        }

        public override bool CanHitPlayer(Player target)
        {
            return target.Hitbox.Intersects(Projectile.Hitbox);
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            target.AddBuff(BuffID.Poisoned, 180);
        }
    }
}
