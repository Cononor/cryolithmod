using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Microsoft.Xna.Framework;

namespace Cryolith.Common.Systems.Genpasses.Biomes
{
    // Spawns rising embers and falling ash while the player is inside the
    // Basalt structure's bounds. Simple, tunable, vanilla-dust-only.
    public class BasaltParticleSystem : ModSystem
    {
        // vars

        // Which vanilla dust IDs to use for each effect.
        private const int EmberDustType = DustID.Torch;
        private const int AshDustType = DustID.Smoke;

        // Chance (out of 100) each tick that a new particle spawns. Higher
        // = denser effect. These are checked independently, so embers and
        // ash can be tuned to completely different densities.
        private const int EmberSpawnChancePercent = 12;
        private const int AshSpawnChancePercent = 8;

        // How far around the player particles can spawn (in tiles).
        private const int SpawnRadiusTiles = 40;

        // Dust scale (size). Vanilla default is around 1.0 - 1.2.
        private const float EmberScale = 2.3f;
        private const float AshScale = 2.7f;

        // Vertical speed. Embers rise (negative Y), ash falls (positive Y).
        private const float EmberRiseSpeed = 1.2f;
        private const float AshFallSpeed = 0.6f;

        public override void PostUpdateEverything()
        {
            Player player = Main.LocalPlayer;

            if (player == null || !player.active || player.dead)
                return;

            if (!BasaltAreaData.IsPlayerInside(player))
                return;

            TrySpawnEmber(player);
            TrySpawnAsh(player);
        }

        private void TrySpawnEmber(Player player)
        {
            if (Main.rand.Next(100) >= EmberSpawnChancePercent)
                return;

            Vector2 spawnPos = RandomPositionNear(player);

            Dust dust = Dust.NewDustPerfect(spawnPos, EmberDustType);
            dust.velocity = new Vector2(Main.rand.NextFloat(-0.3f, 0.3f), -EmberRiseSpeed);
            dust.noGravity = true;
            dust.scale = EmberScale;
        }

        private void TrySpawnAsh(Player player)
        {
            if (Main.rand.Next(100) >= AshSpawnChancePercent)
                return;

            Vector2 spawnPos = RandomPositionNear(player);

            Dust dust = Dust.NewDustPerfect(spawnPos, AshDustType);
            dust.velocity = new Vector2(Main.rand.NextFloat(-0.2f, 0.2f), AshFallSpeed);
            dust.noGravity = true;
            dust.scale = AshScale;
        }

        // Picks a random point within SpawnRadiusTiles of the player, in
        // pixels (Terraria positions are in pixels, 16px per tile).
        private Vector2 RandomPositionNear(Player player)
        {
            int radiusPixels = SpawnRadiusTiles * 16;

            float offsetX = Main.rand.NextFloat(-radiusPixels, radiusPixels);
            float offsetY = Main.rand.NextFloat(-radiusPixels, radiusPixels);

            return player.Center + new Vector2(offsetX, offsetY);
        }
    }
}
