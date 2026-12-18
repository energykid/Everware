using Everware.Common.Systems;
using Everware.Content.Base;
using Everware.Content.Base.Tiles;
using Everware.Utils;
using Terraria.ID;

namespace Everware.Content.Meteor.Tiles;

public class Meteorite : EverTile
{
    public override bool UsesExtraTarget => true;
    public override string Texture => "Everware/Assets/Textures/Misc/Tiles/TransparentDummyTileTexture";
    public override string GlowcoatTileTexture => "Everware/Assets/Textures/Meteor/Tiles/MeteoriteTile";
    
    public override bool HasGlowcoatTileTexture => true;
    public override void SetStaticDefaults()
    {
        base.SetStaticDefaults();
        DustType = DustID.Silt;
        HitSound = SoundID.Tink;
        AddMapEntry(new Color(116, 55, 55));
        TileID.Sets.ChecksForMerge[Type] = true;
        Main.tileMerge[ModContent.TileType<CharredSoilTile>()][Type] = true;
        Main.tileMerge[Type][ModContent.TileType<CharredSoilTile>()] = true;
        TileID.Sets.TouchDamageHot[Type] = true;
        MinPick = 50;
        Main.tileLighted[Type] = true;
        RegisterItemDrop(ItemID.Meteorite);
        Merge = new(
            [Type, ModContent.TileType<ScatterstoneTile>(), ModContent.TileType<MagicStoneTile>()],
            [ModContent.TileType<CharredSoilTile>(), ModContent.TileType<StarCrossedGrassTile>()], 
            Assets.Textures.Misc.Tiles.TestMerge.Asset);
    }
    public override void ModifyFrameMerge(int i, int j, ref int up, ref int down, ref int left, ref int right, ref int upLeft, ref int upRight, ref int downLeft, ref int downRight)
    {
        WorldGen.TileMergeAttempt(-2, ModContent.TileType<CharredSoilTile>(), ref up, ref down, ref left, ref right, ref upLeft, ref upRight, ref downLeft, ref downRight);
    }

    public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b)
    {
        float dist = (new Vector2(i, j).Distance(MeteorLanding.MeteorPosition.ToVector2()));
        float intensity = (float)Math.Sin(-(GlobalTimer.Value / 50f) + dist / 5f);

        r = 0.2f + (0.1f * intensity);
        g = 0.12f + (0.06f * intensity);

        intensity /= (dist / 100);
        
        base.ModifyLight(i, j, ref r, ref g, ref b);
    }

    public override void ExtraDrawSingleTile(int i, int j)
    {
        var asset = Assets.Textures.Meteor.Tiles.MeteoriteTile.Asset;

        int paint = Main.tile[i, j].TileColor;

        Texture2D? texture = null;

        bool useColor = paint > PaintID.None && !TryGetPaintTexture(paint, asset, out texture);

        texture ??= asset.Value;

        DrawingUtils.DrawSlopedTile(Main.spriteBatch, texture, i, j, Color.White, new Vector2(8f, 8f) - ScreenOffset);
    }
    public override void ExtraDrawEverything()
    {
        var glowEffect = Assets.Effects.Misc.GlowBlur.CreateEffect();

        glowEffect.Parameters.Color = new Color(80, 5, 0).ToVector4() * 0.4f;
        glowEffect.Parameters.Radius = 0.02f + ((float)Math.Sin(GlobalTimer.Value / 25f) * 0.005f);
        
        glowEffect.Apply();
        
        Main.spriteBatch.End(out var sb);
        Main.spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.Additive, Main.DefaultSamplerState, null, Main.Rasterizer, glowEffect.Shader, Main.GameViewMatrix.TransformationMatrix);

        Main.spriteBatch.Draw(ExtraTarget.Target, ScreenOffset, ExtraTarget.Target.Bounds, Color.White, 0f, Vector2.Zero, 1f, Main.GameViewMatrix.Effects, 0f);
        
        Main.spriteBatch.End();
        
        var effect = Assets.Effects.Meteor.MeteoriteTileCracks.CreateGlow();

        effect.Parameters.NoiseTexture = Assets.Textures.Misc.PerlinNoise.Asset.Value;
        effect.Parameters.CrackTexture = Assets.Textures.Meteor.Tiles.MeteoriteNoise.Asset.Value;
        effect.Parameters.Lightmap = LightmapSystem.ScreenLightmap.Target;
        effect.Parameters.ScreenPosition = new Vector2(RoundedScreenPosition.X / ExtraTarget.Target.Width, RoundedScreenPosition.Y / ExtraTarget.Target.Height * Main.LocalPlayer.gravDir);
        effect.Parameters.Progress = (Main.LocalPlayer.gravDir == 1 ? GlobalTimer.Value / 10 : GlobalTimer.Value / -10) * -0.005f;
        effect.Parameters.NoiseScale = new Vector2(2f, 1f) * 0.6f;
        effect.Parameters.ScreenResolution = ExtraTarget.Target.Size();
        effect.Parameters.NoiseResolution = Assets.Textures.Misc.PerlinNoise.Asset.Size();
        effect.Parameters.CrackResolution = Assets.Textures.Meteor.Tiles.MeteoriteNoise.Asset.Size();
        effect.Parameters.CrackColors = new Vector4[3]
        {
            Color.DarkRed.ToVector4(), Color.OrangeRed.ToVector4(), Color.Orange.ToVector4()
        };
        effect.Parameters.OutlineColor1 = new Color(143, 43, 58).ToVector4();
        effect.Parameters.OutlineColor2 = new Color(28, 17, 28).ToVector4();
        effect.Parameters.DodgeColor = new Color(58, 43, 58).ToVector4();
        effect.Parameters.DodgeColor2 = new Color(143, 43, 58).ToVector4();

        effect.Apply();

        Main.spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, Main.DefaultSamplerState, null, Main.Rasterizer, effect.Shader, Main.GameViewMatrix.TransformationMatrix);

        Main.spriteBatch.Draw(ExtraTarget.Target, ScreenOffset, ExtraTarget.Target.Bounds, Color.Yellow, 0f, Vector2.Zero, 1f, Main.GameViewMatrix.Effects, 0f);

        Main.spriteBatch.Restart(sb);
    }
}