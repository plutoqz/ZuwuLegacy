using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace ZuwuLegacy.Content.Projectiles
{
    public class RushouAxe : ModProjectile
    {
        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = 1;
        }

        public override void SetDefaults()
        {
            Projectile.width = 80;
            Projectile.height = 120;
            Projectile.hostile = true;
            Projectile.friendly = false;
            Projectile.tileCollide = true;
            Projectile.timeLeft = 180;
            Projectile.penetrate = 1;
            Projectile.damage = 45;
            Projectile.knockBack = 4f;
        }

        public override void AI()
        {
            // 巨斧旋转效果
            Projectile.rotation += 0.15f * Projectile.direction;

            // 撞到方块后停留并消失
            if (Projectile.tileCollide && Projectile.velocity.Y > 0)
            {
                Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.GoldCoin);
            }
        }

        public override void OnKill(int timeLeft)
        {
            for (int i = 0; i < 10; i++)
            {
                Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.GoldCoin);
            }
        }
    }
}
