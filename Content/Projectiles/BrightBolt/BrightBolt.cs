using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Microsoft.Xna.Framework;

namespace Cryolith.Content.Projectiles.BrightBolt
{
    public class BrightBolt : ModProjectile
    {
        public int LifetimeTicks { get; private set; } = 180;
        public int FrameCount { get; private set; } = 8;
        public int BaseDamage { get; private set; } = 50;
        public float Speed { get; private set; } = 20f;

        private int _frame = 0;
        private int _frameCounter = 0;

        public override void SetDefaults()
        {
            Projectile.width = 34;
            Projectile.height = 40;
            Projectile.aiStyle = 0;
            Projectile.friendly = true;
            Projectile.hostile = false;
            Projectile.DamageType = DamageClass.Magic;
            Projectile.velocity = new Vector2(Speed, 0f);

            LifetimeTicks = 180;
            FrameCount = 8;
            
            // Tell tModLoader how many vertical frames your texture has
            Main.projFrames[Projectile.type] = FrameCount;
        }

        public override void AI()
        {
            _frameCounter++;
            if (_frameCounter >= 6)
            {
                _frameCounter = 0;
                _frame = (_frame + 1) % FrameCount;
                Projectile.frame = _frame;
            }

            LifetimeTicks--;
            if (LifetimeTicks <= 0)
            {
                SpawnEndOfLifeDust();
                Projectile.Kill();
            }
        }

        private void SpawnEndOfLifeDust()
        {
            int dustType = DustID.BlueCrystalShard;

            for (int i = 0; i < 12; i++)
            {
                Vector2 dir = Main.rand.NextVector2Circular(1f, 1f);
                Dust dust = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, dustType);
                if (dust != null)
                {
                    dust.velocity = dir * (2.0f * Main.rand.NextFloat(0.0f, 1.5f));
                    dust.noGravity = true;
                    dust.scale *= 1.2f;
                    dust.color = Color.LightBlue;
                }
            }

            Lighting.AddLight(Projectile.Center, 0.4f, 0.6f, 1f);
        }
    }
}
