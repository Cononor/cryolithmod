using Terraria;
using Terraria.ModLoader;
using Terraria.ID;
using Microsoft.Xna.Framework;

namespace Cryolith.Content.Tiles.Citrine
{
    internal class CitrineOre : ModTile
    {
        public override void SetStaticDefaults()
        {
            TileID.Sets.Ore[Type] = true;

            Main.tileSolid[Type] = true;
            Main.tileMergeDirt[Type] = true;
            Main.tileBlockLight[Type] = true;
            Main.tileShine[Type] = 900;
            Main.tileShine2[Type] = true;
            Main.tileSpelunker[Type] = true;
            Main.tileOreFinderPriority[Type] = 350;

            AddMapEntry(new Color(255, 152, 84), CreateMapEntryName());

            DustType = DustID.Cloud;
            
            HitSound = SoundID.Tink;

            MineResist = 2.5f;
            MinPick = 100;
        }
    }
}