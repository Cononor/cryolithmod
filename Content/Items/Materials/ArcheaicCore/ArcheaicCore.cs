using Microsoft.CodeAnalysis.FlowAnalysis.DataFlow.DisposeAnalysis;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

//used only for making the archeon

namespace Cryolith.Content.Items.Materials.ArcheaicCore
{
    public class ArcheaicCore : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 2;
            Item.height = 2;
            Item.value = Item.buyPrice(silver: 5); // 5 silver
            Item.rare = ItemRarityID.Blue;
            Item.autoReuse = true;
            Item.maxStack = 9999;
        }


 
    }
}