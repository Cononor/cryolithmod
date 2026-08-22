using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Cryolith.Content.Items.Weapons.Ranged.FlareRitfle
{
    public class FlareRitfle : ModItem
    {
        public override void SetDefaults()
        {
            Item.damage = 5;
            Item.width = 8;
            Item.height = 18;
            Item.useTime = 8;
            Item.useAnimation = 8;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.knockBack = 1f;
            Item.value = Terraria.Item.sellPrice(copper: 0, silver: 0, gold: 12);
            Item.rare = ItemRarityID.Blue;
            Item.UseSound = SoundID.Item11;
            Item.autoReuse = true;
            Item.shootSpeed = 16f;
            Item.shoot = ProjectileID.Flare;
            Item.useAmmo = AmmoID.Flare;
            Item.DamageType = DamageClass.Melee;
        }

        public override void AddRecipes()
        {
            Recipe recipe1 = CreateRecipe();
            recipe1.AddIngredient(ItemID.FlareGun, 1);
            recipe1.AddIngredient(ItemID.IllegalGunParts, 1);
            recipe1.AddIngredient(ItemID.IronBar, 5);
            recipe1.AddIngredient(ItemID.FallenStar, 1);
            recipe1.AddTile(TileID.Anvils);
            recipe1.Register();

            Recipe recipe2 = CreateRecipe();
            recipe2.AddIngredient(ItemID.FlareGun, 1);
            recipe2.AddIngredient(ItemID.IllegalGunParts, 1);
            recipe2.AddIngredient(ItemID.LeadBar, 5); 
            recipe2.AddIngredient(ItemID.FallenStar, 1);
            recipe2.AddTile(TileID.Anvils);
            recipe2.Register();
        }
    }
}