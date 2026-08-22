using Terraria.ID;
using Terraria.ModLoader;
using Terraria.GameContent.Creative;
using Cryolith.Content.Projectiles;
using Cryolith.Content.Items.Weapons.Ranged.Iceshot;
using Cryolith.Content.Projectiles.CryoshotProj;

namespace Cryolith.Content.Items.Ammo.Cryoshot
{
    internal class Cryoshot : ModItem
    {
        public override void SetStaticDefaults()
        {
            CreativeItemSacrificesCatalog.Instance.SacrificeCountNeededByItemId[Type] = 100;
        }

        public override void SetDefaults()
        {
            Item.width = 8;
            Item.height = 8;
            Item.damage = 30;
            Item.DamageType = DamageClass.Ranged;
            Item.knockBack = 2.5f;
            Item.maxStack = 999;
            Item.consumable = true;
            Item.ammo = AmmoID.Bullet;
            Item.shoot = ModContent.ProjectileType<CryoshotProj>();
        }


        public static bool IsAllowedWeapon(int weaponItemType)
        {
            return weaponItemType == ModContent.ItemType<Iceshot>();
        }
    }
}