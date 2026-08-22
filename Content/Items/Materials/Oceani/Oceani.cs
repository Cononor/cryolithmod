using Terraria;
using Terraria.ID;
using Terraria.ModLoader;


namespace Cryolith.Content.Items.Materials.Oceani
{
    public class Oceani : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 16;
            Item.height = 16;
            Item.value = Item.buyPrice(silver: 2); 
            Item.rare = ItemRarityID.Blue;
            Item.autoReuse = true;
            Item.maxStack = 999;
        } 
    }
}