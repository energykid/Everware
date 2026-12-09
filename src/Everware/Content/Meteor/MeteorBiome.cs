namespace Everware.Content.Meteor;

public class MeteorBiome : ModBiome
{
    public override int Music => Assets.Sounds.Music.Meteor.Slot;
    public override SceneEffectPriority Priority => SceneEffectPriority.BiomeHigh;
    
    public override bool IsBiomeActive(Player player)
    {
        return Main.LocalPlayer.GetModPlayer<MeteorMusicStats>().meteorTiles > 1500 && (player.Center.Y / 16f) < Main.worldSurface;
    }
    public override void Load()
    {
        On_Main.DrawSurfaceBG_BackMountainsStep1 += DrawMeteorGlow;
        On_Main.DrawSurfaceBG += DrawMeteorBackground;
    }

    private void DrawMeteorBackground(On_Main.orig_DrawSurfaceBG orig, Main self, SpriteBatchBeginner parentSpriteBatchBeginner, float? verticalParallaxOverride)
    {
        orig(self, parentSpriteBatchBeginner, verticalParallaxOverride);
        
        if (Main.BackgroundEnabled && !Main.gameMenu)
        {
            var asset = Assets.Textures.Meteor.MeteorBackground.Asset;
        
            Color c = Main.ColorOfSurfaceBackgroundsBase.MultiplyRGBA(new Color(MeteorEffectSystem.Intensity,MeteorEffectSystem.Intensity,MeteorEffectSystem.Intensity,MeteorEffectSystem.Intensity));

            float sc = 2f;
            
            for (int i = 0; i < 5; i++)
            {
                float yTop = ((MeteorLanding.MeteorPosition.Y * 16) - Main.screenPosition.Y) / 1.75f;
                yTop -= 200;
                float xPos = (Main.Camera.ScaledPosition.X / 1.5f + i * (asset.Width() * sc)) % (asset.Width() * 3 * sc);
                float yPos = yTop;
                Main.spriteBatch.Draw(asset.Value, new Vector2(Main.screenWidth - xPos, yPos), asset.Frame(), c, 0.0f, Vector2.Zero, sc, SpriteEffects.None, 0);
            }
        }
    }

    private void DrawMeteorGlow(On_Main.orig_DrawSurfaceBG_BackMountainsStep1 orig, Main self, float backgroundTopMagicNumber, float bgGlobalScaleMultiplier, int pushBgTopHack)
    {
        orig(self, backgroundTopMagicNumber, bgGlobalScaleMultiplier, pushBgTopHack);
        
        var asset = Assets.Textures.Misc.SinglePixel.Asset;

        var eff = Assets.Effects.Meteor.MeteorBackground.CreateEffect();
        eff.Apply();

        Main.spriteBatch.End(out var sb);
        Main.spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, Main.DefaultSamplerState, null, null, eff.Shader);
        Main.EntitySpriteDraw(asset.Value, Vector2.Zero, asset.Frame(), Color.White.MultiplyRGBA(new(MeteorEffectSystem.Intensity, MeteorEffectSystem.Intensity, MeteorEffectSystem.Intensity, MeteorEffectSystem.Intensity)), 0f, Vector2.Zero, new Vector2(Main.screenWidth * 5f, Main.screenHeight * 3f), Main.GameViewMatrix.Effects);
        Main.spriteBatch.Restart(sb);
    }

    public override void Unload()
    {
        On_Main.DrawSurfaceBG_BackMountainsStep1 -= DrawMeteorGlow;
        On_Main.DrawSurfaceBG -= DrawMeteorBackground;
    }
}

public class MeteorEffectSystem : ModSystem
{
    // this override just removes vanilla meteor logic completely
    // if WorldGen.spawnMeteor is false, none of the logic in Main.HandleMeteorFall will run
    // i could detour without an orig which would be more "thorough" but  nuh uh
    public override void PreUpdateTime()
    {
        WorldGen.spawnMeteor = false;
    }
    public static float Intensity = 0f;
    public override void ModifySunLightColor(ref Color tileColor, ref Color backgroundColor)
    {
        tileColor *= (1f - (Intensity * 0.6f));
        backgroundColor = backgroundColor.MultiplyRGBA(new Color((1f - (Intensity * 0.5f)), (1f - (Intensity * 0.68f)), (1f - (Intensity * 0.45f))));

        base.ModifySunLightColor(ref tileColor, ref backgroundColor);
    }

    public override void TileCountsAvailable(ReadOnlySpan<int> tileCounts)
    {
        Main.LocalPlayer.GetModPlayer<MeteorMusicStats>().meteorTiles += tileCounts[MeteorGeneration.CharredSoil];
        Main.LocalPlayer.GetModPlayer<MeteorMusicStats>().meteorTiles += tileCounts[MeteorGeneration.MagicStone];
        Main.LocalPlayer.GetModPlayer<MeteorMusicStats>().meteorTiles += tileCounts[MeteorGeneration.StarCrossedGrass];
        Main.LocalPlayer.GetModPlayer<MeteorMusicStats>().meteorTiles += tileCounts[MeteorGeneration.MeteoriteOre];
    }

    public override void ResetNearbyTileEffects()
    {
        Main.LocalPlayer.GetModPlayer<MeteorMusicStats>().meteorTiles = 0;
    }

    [ModSystemHooks.PostUpdateEverything]
    public void LightingStuff()
    {
        if (Main.LocalPlayer.InModBiome<MeteorBiome>() && Main.LocalPlayer.Center.Y < Main.worldSurface * 16f)
        {
            Intensity += 0.02f;
        }
        else
        {
            Intensity -= 0.02f;
        }

        Intensity = Math.Clamp(Intensity, 0f, 1f);
        if (Intensity > 0.05f)
        {
            for (int i = 0; i < Main.screenWidth / 16; i++)
                for (int j = 0; j < Main.screenHeight / 16; j++)
                    Lighting.AddLight(Main.screenPosition + (new Vector2(i, j) * 16f), new Vector3(0.01f));
        }
    }
}