using Cryolith.Content.Items.Materials.Oceani;
using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;

namespace Cryolith.GlobalNPCs
{
	public class SquidlGlobal : GlobalNPC
	{
		public override void ModifyNPCLoot(NPC npc, NPCLoot npcLoot)
		{
			if (npc.type == NPCID.Squid)
			{
				/*
				int myItemType = ModContent.ItemType<Oceani>(); 
				npcLoot.Add(ItemDropRule.Common(myItemType, 3)); */
			}
		}
	}
}