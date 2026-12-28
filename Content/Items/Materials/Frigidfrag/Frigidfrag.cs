using Terraria;
using Terraria.ID;
using Terraria.ModLoader;


namespace Cryolith.Content.Items.Materials.Frigidfrag
{
    public class Frigidfrag : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 2;
            Item.height = 2;
            Item.value = Item.buyPrice(silver: 12);
            Item.rare = ItemRarityID.Blue;
            Item.autoReuse = true;
            Item.maxStack = 9999;
        }

    }
}