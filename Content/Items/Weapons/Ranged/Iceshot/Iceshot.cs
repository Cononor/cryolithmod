using Cryolith.Content.Projectiles;
using Cryolith.Content.Projectiles.CryoshotProj;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

//gun

namespace Cryolith.Content.Items.Weapons.Ranged.Iceshot
{
    public class Iceshot : ModItem
    {
        public override void SetDefaults()
        {
            Item.damage = 44;
            Item.width = 48;
            Item.height = 24;
            Item.useTime = 10;
            Item.useAnimation = 10;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.knockBack = 2.5f;
            Item.value = Item.sellPrice(copper: 0, silver: 0, gold: 30);
            Item.rare = ItemRarityID.Orange;
            Item.UseSound = SoundID.Item11;
            Item.autoReuse = true;
            Item.shootSpeed = 19f;
            Item.shoot = ModContent.ProjectileType<CryoshotProj>();
            Item.useAmmo = AmmoID.Bullet;
            Item.DamageType = DamageClass.Ranged;
        }
    }
}
