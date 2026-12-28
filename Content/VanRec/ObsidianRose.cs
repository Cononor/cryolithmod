using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Cryolith.Content.Items.Materials.PlantFibres;

namespace Cryolith.Content.VanRec
{
    public class ObsidianRose : ModSystem
    {
        public override void AddRecipes()
        {
            Recipe recipe = Recipe.Create(ItemID.ObsidianRose);
            recipe.AddIngredient(ModContent.ItemType<PlantFibre>(), 10);
            recipe.AddIngredient(ItemID.Fireblossom, 3);
            recipe.AddIngredient(ItemID.HellstoneBar, 10);
            recipe.AddIngredient(ItemID.Daybloom, 3);
            recipe.AddIngredient(ItemID.AshBlock, 20);
            recipe.AddIngredient(ItemID.AshWood, 10);
            recipe.AddIngredient(ItemID.Obsidian, 10);
			recipe.AddTile(TileID.WorkBenches);
            recipe.Register();
        }
    }
}
