using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Microsoft.Xna.Framework;

namespace Cryolith.Content.Projectiles.CitrineStaffProj
{
    public class CitrineStaffProj : ModProjectile
    {
        public int LifetimeTicks { get; private set; } = 180;
        public int BaseDamage { get; private set; } = 50;
        public float Speed { get; private set; } = 24f; // slightly faster than the old 20f

        public override void SetDefaults()
        {
            Projectile.width = 34;
            Projectile.height = 40;
            Projectile.aiStyle = -1; // custom AI, straight-line flight like gem bolts
            Projectile.friendly = true;
            Projectile.hostile = false;
            Projectile.DamageType = DamageClass.Magic;
            Projectile.velocity = new Vector2(Speed, 0f);
            Projectile.tileCollide = true;
            Projectile.ignoreWater = true;
            Projectile.penetrate = 1;

            LifetimeTicks = 180;
        }

        public override void AI()
        {
            // Continuous ruby dust trail while flying - this is the part
            // that gives gem bolts their signature glowing streak look,
            // rather than only spawning dust when the projectile dies.
            for (int i = 0; i < 2; i++)
            {
                Dust dust = Dust.NewDustDirect(
                    Projectile.position,
                    Projectile.width,
                    Projectile.height,
                    DustID.GemRuby
                );

                dust.velocity = Projectile.velocity * 0.1f + Main.rand.NextVector2Circular(0.5f, 0.5f);
                dust.noGravity = true;
                dust.scale *= 1.1f;
            }

            Lighting.AddLight(Projectile.Center, 0.6f, 0.15f, 0.15f); // warm ruby-red glow

            LifetimeTicks--;
            if (LifetimeTicks <= 0)
            {
                SpawnEndOfLifeDust();
                Projectile.Kill();
            }
        }

        private void SpawnEndOfLifeDust()
        {
            for (int i = 0; i < 12; i++)
            {
                Vector2 dir = Main.rand.NextVector2Circular(1f, 1f);
                Dust dust = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.GemRuby);
                if (dust != null)
                {
                    dust.velocity = dir * (2.0f * Main.rand.NextFloat(0.0f, 1.5f));
                    dust.noGravity = true;
                    dust.scale *= 1.2f;
                }
            }

            Lighting.AddLight(Projectile.Center, 0.6f, 0.15f, 0.15f);
        }
    }
}