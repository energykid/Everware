using Everware.Content.Reliquary;
using System.Collections.Generic;
using System.IO;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
using Terraria.GameContent.Personalities;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader.IO;

namespace Everware.Content.Gallery.Sculptor;

[AutoloadHead]
public class SculptorNPC : ModNPC
{
    public override void ModifyNPCLoot(NPCLoot npcLoot)
    {
        npcLoot.Add(new ExcessiveForceDropRule(1));
    }

    public int NameIndex = 0;
    public override string Texture => "Everware/Assets/Textures/Gallery/Sculptor/SculptorNPC";
    private static Profiles.StackedNPCProfile Profile;
    public bool Focused = false;
    public int FocusedPlayer = -1;
    public override bool CanTownNPCSpawn(int numTownNPCs)
    {
        return SculptorTownNPCArrivalSystem.SculptorAvailable;
    }
    public override void SendExtraAI(BinaryWriter writer)
    {
        base.SendExtraAI(writer);
        writer.Write(NameIndex);
        writer.Write(Focused);
    }
    public override void ReceiveExtraAI(BinaryReader reader)
    {
        base.ReceiveExtraAI(reader);
        Focused = reader.ReadBoolean();
        NameIndex = reader.ReadInt32();
    }
    public override void SetDefaults()
    {
        NPC.townNPC = true;
        NPC.friendly = true;
        NPC.width = 18;
        NPC.height = 40;
        NPC.aiStyle = NPCAIStyleID.Passive;
        NPC.damage = 30;
        NPC.defense = 15;
        NPC.lifeMax = 250;
        NPC.HitSound = SoundID.NPCHit1;
        NPC.DeathSound = SoundID.NPCDeath1;
        NPC.knockBackResist = 0.5f;

        NameIndex = Main.rand.Next(FirstNameList.Count);
        NPC.netUpdate = true;

        AnimationType = NPCID.Guide;
    }

    public override void TownNPCAttackStrength(ref int damage, ref float knockback)
    {
        damage = 23;
        knockback = 1.5f;
        base.TownNPCAttackStrength(ref damage, ref knockback);
    }
    
    public override void DrawTownAttackSwing(ref Texture2D item, ref Rectangle itemFrame, ref int itemSize, ref float scale, ref Vector2 offset)
    {
        item = Assets.Textures.Gallery.Sculptor.ExcessiveForce.Asset.Value;
        itemFrame = item.Frame();
        base.DrawTownAttackSwing(ref item, ref itemFrame, ref itemSize, ref scale, ref offset);
    }

    public override string GetChat()
    {
        List<string> key = ["One", "Two", "Three", "Four", "Five", "Six"];
        return Mods.Everware.NPCs.SculptorNPC.Dialogue.Greeting.GetChildText(key[Main.rand.Next(key.Count)]).Value;
    }

    private sealed class TradeInteraction : NPCInteraction
    {
        public override bool Condition() => true;

        public override string GetText() => Mods.Everware.NPCs.SculptorNPC.Chisel.GetTextValue();

        public override void Interact()
        {
            var npc = TalkNPC;

            if (npc.ModNPC is not SculptorNPC self)
            {
                return;
            }

            ReliquaryUISystem.OpenTrade(npc);
            self.Focused = true;
            self.FocusedPlayer = Main.myPlayer;
            npc.netUpdate = true;
        }
    }

    public override void RegisterChatButtons(NPCInteractionList interactions)
    {
        interactions.Prepend(new TradeInteraction());
    }

    public override void SetStaticDefaults()
    {
        base.SetStaticDefaults();

        NPC.Happiness
            .SetBiomeAffection<SnowBiome>(AffectionLevel.Love)
            .SetBiomeAffection<HallowBiome>(AffectionLevel.Like)
            .SetBiomeAffection<ForestBiome>(AffectionLevel.Like)
            .SetBiomeAffection<DesertBiome>(AffectionLevel.Dislike)
            .SetBiomeAffection<JungleBiome>(AffectionLevel.Hate)

            .SetNPCAffection(NPCID.Painter, AffectionLevel.Love)
            .SetNPCAffection(NPCID.DyeTrader, AffectionLevel.Like)
            .SetNPCAffection(NPCID.Mechanic, AffectionLevel.Like)
            .SetNPCAffection(NPCID.Angler, AffectionLevel.Dislike)
            .SetNPCAffection(NPCID.GoblinTinkerer, AffectionLevel.Dislike)
            .SetNPCAffection(NPCID.Pirate, AffectionLevel.Hate);

        Main.npcFrameCount[Type] = 25; // The amount of frames the NPC has
        
        NPCID.Sets.ExtraFramesCount[Type] = 9; // Generally for Town NPCs, but this is how the NPC does extra things such as sitting in a chair and talking to other NPCs.
        NPCID.Sets.AttackFrameCount[Type] = 4;
        NPCID.Sets.DangerDetectRange[Type] = 100; // The amount of pixels away from the center of the npc that it tries to attack enemies.
        NPCID.Sets.PrettySafe[Type] = 400;
        NPCID.Sets.AttackType[Type] = 3; // Swings a weapon.
        NPCID.Sets.AttackTime[Type] = 15; // The amount of time it takes for the NPC's attack animation to be over once it starts.
        NPCID.Sets.AttackAverageChance[Type] = 30;
        NPCID.Sets.HatOffsetY[Type] = 4; // For when a party is active, the party hat spawns at a Y offset.
        NPCID.Sets.ShimmerTownTransform[Type] = true; // This set says that the Town NPC has a Shimmered form. Otherwise, the Town NPC will become transparent when touching Shimmer like other enemies.

        // This sets entry is the most important part of this NPC. Since it is true, it tells the game that we want this NPC to act like a town NPC without ACTUALLY being one.
        // What that means is: the NPC will have the AI of a town NPC, will attack like a town NPC, and have a shop (or any other additional functionality if you wish) like a town NPC.
        // However, the NPC will not have their head displayed on the map, will de-spawn when no players are nearby or the world is closed, and will spawn like any other NPC.
        NPCID.Sets.ActsLikeTownNPC[Type] = true;

        // To reiterate, since this NPC isn't technically a town NPC, we need to tell the game that we still want this NPC to have a custom/randomized name when they spawn.
        // In order to do this, we simply make this hook return true, which will make the game call the TownNPCName method when spawning the NPC to determine the NPC's name.
        NPCID.Sets.SpawnsWithCustomName[Type] = true;

        // Connects this NPC with a custom emote.
        // This makes it when the NPC is in the world, other NPCs will "talk about him".
        // NPCID.Sets.FaceEmote[Type] = ModContent.EmoteBubbleType<ExampleBoneMerchantEmote>();

        // The vanilla Bone Merchant cannot interact with doors (open or close them, specifically), but if you want your NPC to be able to interact with them despite this,
        // uncomment this line below.
        NPCID.Sets.AllowDoorInteraction[Type] = true;

        // Influences how the NPC looks in the Bestiary
        NPCID.Sets.NPCBestiaryDrawModifiers drawModifiers = new NPCID.Sets.NPCBestiaryDrawModifiers()
        {
            Velocity = 1f, // Draws the NPC in the bestiary as if its walking +1 tiles in the x direction
            Direction = 1 // -1 is left and 1 is right. NPCs are drawn facing the left by default but ExamplePerson will be drawn facing the right
        };

        NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, drawModifiers);

        Profile = new Profiles.StackedNPCProfile(
                new Profiles.DefaultNPCProfile(Texture, NPCHeadLoader.GetHeadSlot(HeadTexture), Texture + "_Party"),
                new Profiles.DefaultNPCProfile(Texture, NPCHeadLoader.GetHeadSlot(HeadTexture), Texture + "_Party")
            );
    }
    public override ITownNPCProfile TownNPCProfile()
    {
        return Profile;
    }
    public override bool CanChat()
    {
        return true;
    }

    public static List<String> FirstNameList =
    [
        "Gardner",
        "Toryn",
        "Ennst",
        "Arnstron",
        "Thien",
        "Nell"
    ];

    public static List<String> LastNameList =
    [
        "Ormsson",
        "Welsson",
        "Ferrensson",
        "Felsson",
        "Errensson",
        "Deiusson"
    ];
    public override List<string> SetNPCNameList()
    {
        if (NPC.IsABestiaryIconDummy) return base.SetNPCNameList();
        return [FirstNameList[NameIndex]];
    }
    public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
    {
        // We can use AddRange instead of calling Add multiple times in order to add multiple items at once
        bestiaryEntry.Info.AddRange([
            // Sets the preferred biomes of this town NPC listed in the bestiary.
            // With Town NPCs, you usually set this to what biome it likes the most in regards to NPC happiness.
            BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.Snow,

				// Sets your NPC's flavor text in the bestiary. (use localization keys)
				new FlavorTextBestiaryInfoElement("Mods.Everware.Bestiary.Sculptor")
        ]);
    }
    public override void HitEffect(NPC.HitInfo hit)
    {
        int num = NPC.life > 0 ? 4 : 12;

        for (int k = 0; k < num; k++)
        {
            Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.Blood);
        }

        if (NPC.life <= 0)
            for (int i = 0; i < 5; i++)
                Gore.NewGore(NPC.GetSource_Death(), NPC.position + new Vector2(0, 20), NPC.velocity, ModContent.GoreType<SculptorGore>());
    }
    public override void TownNPCAttackSwing(ref int itemWidth, ref int itemHeight)
    {
        itemWidth = 30;
        itemHeight = 30;
    }
    public override void AI()
    {
        if (Focused)
        {
            NPC.velocity.X = 0f;
            if (Main.player.IndexInRange(FocusedPlayer))
            {
                NPC.direction = Math.Sign(Main.player[FocusedPlayer].Center.X - NPC.Center.X);
            }
        }
    }

    public override void SaveData(TagCompound tag)
    {
        tag.Set("NameIndex", NameIndex);
    }

    public override void LoadData(TagCompound tag)
    {
        NameIndex = tag.GetInt("NameIndex");
    }
}
public class SculptorTownNPCArrivalSystem : ModSystem
{
    public static bool SculptorAvailable = false;
    public static Vector2 SculptorPosition = Vector2.Zero;
    public static string SculptorName = "";
    public override void PreSaveAndQuit()
    {
        int npc = NPC.FindFirstNPC(ModContent.NPCType<SculptorNPC>());
        if (npc != -1)
        {
            SculptorPosition = Main.npc[npc].position;
            SculptorName = Main.npc[npc].GivenName;
        }
        else
        {
            SculptorPosition = Vector2.Zero;
            SculptorName = "";
        }
    }
    public override void PostWorldGen()
    {
        SculptorAvailable = false;
        SculptorPosition = Vector2.Zero;
        SculptorName = "";
    }
    public override void SaveWorldData(TagCompound tag)
    {
        if (SculptorAvailable)
            tag.Add("Everware Sculptor Available", true);

        // respawn the sculptor manually if world is left and rejoined
        // this is because town NPCs despawn by default on leaving the world if they have no home;
        // but the gallery can also be the sculptor's "home"

        tag.Add("Everware Sculptor Position", SculptorPosition);
        tag.Add("Everware Sculptor Name", SculptorName);
    }
    public override void LoadWorldData(TagCompound tag)
    {
        if (tag.TryGet("Everware Sculptor Available", out bool available))
        {
            SculptorAvailable = available;
        }
        if (tag.TryGet("Everware Sculptor Position", out Vector2 position))
        {
            if (NPC.CountNPCS(ModContent.NPCType<SculptorNPC>()) == 0 && position != Vector2.Zero)
            {
                NPC npc = NPC.NewNPCDirect(new EntitySource_Misc("Sculptor Respawn"), (int)position.X, (int)position.Y, ModContent.NPCType<SculptorNPC>());
                if (tag.TryGet("Everware Sculptor Name", out string name))
                {
                    npc.GivenName = name;
                }
            }
        }
    }
}

public class SculptorGore : ModGore
{
    public static byte Row = 0;
    public override string Texture => "Everware/Assets/Textures/Gallery/Sculptor/SculptorNPC_Gore";
    public override void OnSpawn(Gore gore, IEntitySource source)
    {
        base.OnSpawn(gore, source);
        gore.Frame = new SpriteFrame(1, 5)
        {
            CurrentRow = Row
        };
        Row++;
        if (Row >= 5) Row = 0;
    }
}