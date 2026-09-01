using Terraria;
using Terraria.ModLoader;
using Terraria.ID;
using Microsoft.Xna.Framework;

namespace Cryolith.Content.Tiles.Basalt.BasaltBlock
{
    internal class BasaltBlockTile : ModTile
    {
        public override void SetStaticDefaults()
        {
            // Core physical properties for solid building blocks
            Main.tileSolid[Type] = true;
            Main.tileMergeDirt[Type] = true;
            Main.tileBlockLight[Type] = true;

            // Map settings
            AddMapEntry(new Color(48, 4, 1), CreateMapEntryName());

            // Mining settings
            HitSound = SoundID.Tink;
            MineResist = 1.5f;
            MinPick = 0;       
        }
    }
}
