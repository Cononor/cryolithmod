using Terraria;
using Terraria.ID;
using Terraria.GameContent.Creative;
using Terraria.ModLoader;
using Cryolith.Content.Tiles.Basalt.BasaltBlock; 

namespace Cryolith.Content.Items.Placeables.Basalt.BasaltBlock 
{ 
    internal class BasaltBlockItem : ModItem 
    { 
        public override void SetStaticDefaults() 
        { 
            CreativeItemSacrificesCatalog.Instance.SacrificeCountNeededByItemId[(int)Type] = 100; 
            ItemID.Sets.SortingPriorityMaterials[Type] = 58; 
        } 

        public override void SetDefaults() 
        { 
            Item.width = 12; 
            Item.height = 12; 
            Item.maxStack = 9999; 
            Item.consumable = true; 
            Item.value = Item.buyPrice(copper: 2); 
            Item.useStyle = ItemUseStyleID.Swing; 
            Item.useAnimation = 15; 
            Item.useTime = 10; 
            Item.useTurn = true; 
            Item.autoReuse = true; 

            Item.createTile = ModContent.TileType<BasaltBlockTile>(); 
        } 
    } 
}
