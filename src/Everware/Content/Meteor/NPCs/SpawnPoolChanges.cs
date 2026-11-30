using System.Collections.Generic;
using Terraria.ID;

namespace Everware.Content.Meteor.NPCs;

public class SpawnPoolChanges : GlobalNPC
{
    public override void EditSpawnPool(IDictionary<int, float> pool, NPC.Spawner spawner)
    {
        if (spawner.Player.InModBiome<MeteorBiome>())
        {
            pool[0] = 0f;
            pool[NPCID.MeteorHead] = 0.2f;
            pool[NPCID.EnchantedNightcrawler] = 0.075f;
        }
        base.EditSpawnPool(pool, spawner);
    }
}
