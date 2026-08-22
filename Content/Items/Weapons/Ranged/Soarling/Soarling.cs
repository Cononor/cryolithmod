using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Microsoft.Xna.Framework; // for Vector2
using Terraria.DataStructures; // for EntitySource_ItemUse_WithAmmo

namespace Cryolith.Content.Items.Weapons.Ranged.Soarling
{
    // skysource drop
    //bow

    public class Soarling : ModItem
    {
        public override void SetDefaults()
        {
            Item.damage = 52;
            Item.width = 19; 
            Item.height = 32;
            Item.useAnimation = 32;
            Item.useTime = 32;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.knockBack = 2.5f;
            Item.value = Item.sellPrice(copper: 0, silver: 0, gold: 18);
            Item.rare = ItemRarityID.Orange;
            Item.UseSound = SoundID.Item5;
            Item.autoReuse = true;
            Item.shootSpeed = 15f;
            Item.shoot = ProjectileID.HolyArrow;
            Item.useAmmo = AmmoID.Arrow;
            Item.DamageType = DamageClass.Ranged;
        }

        //Even Arc style: 3-5 projectiles with an even spread
        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            int numberProjectiles = 3;
            float rotationAmount = MathHelper.ToRadians(7f); 
            for (int i = 0; i < numberProjectiles; i++)
            {
                float offset = 0f;
                if (numberProjectiles > 1)
                {
                    offset = MathHelper.Lerp(-rotationAmount / 2f, rotationAmount / 2f, i / (float)(numberProjectiles - 1));
                }
                Vector2 perturbedVelocity = velocity.RotatedBy(offset);
                Projectile.NewProjectile(source, position, perturbedVelocity, type, damage, knockback, player.whoAmI);
            }
            return false; 
        }
    }
}