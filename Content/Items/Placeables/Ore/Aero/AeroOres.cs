using Terraria;
using Terraria.ModLoader;
using Terraria.GameContent.Creative;
using Terraria.ID;
using static Cryolith.Content.Tiles.Aero.AeroOre;
using Cryolith.Content.Tiles.Aero;

namespace Cryolith.Content.Items.Placeables.Ore.Aero
{
    internal class AeroOres : ModItem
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
            Item.value = Item.buyPrice(copper: 35);

            Item.useStyle = ItemUseStyleID.Swing;
            Item.useAnimation = 15;
            Item.useTime = 10;
            Item.useTurn = true;
            Item.autoReuse = true;

            Item.createTile = ModContent.TileType<AeroOre>();
        }
    }
}