using Terraria;
using Terraria.ModLoader;
using Terraria.ID;
using Terraria.GameContent.Creative;
using Cryolith.Content.Items.Placeables.Ore.Citrine;

namespace Cryolith.Content.Items.Accessories.CitrineAmulet
{
    internal class CitrineAmulets : ModItem
    {
        public override void SetStaticDefaults()
        {
            CreativeItemSacrificesCatalog.Instance.SacrificeCountNeededByItemId[Type] = 1;
        }

        public override void SetDefaults()
        {
            Item.width = 20;
            Item.height = 20;
            Item.accessory = true;
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.manaCost -= 0.12f; 
            player.statManaMax2 += 55;

            if (player.statLife < player.statLifeMax2 * 0.2f) 
            {
                player.moveSpeed += 0.10f; 
                player.manaCost -= 0.04f; 
            }
        }

        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient(ItemID.AntlionMandible, 3);
            recipe.AddIngredient(ItemID.DesertFossil, 20);
            recipe.AddIngredient(ModContent.ItemType<Citrinebar>(), 7);
            recipe.AddTile(TileID.Anvils);
            recipe.Register();
        }
    }
}
