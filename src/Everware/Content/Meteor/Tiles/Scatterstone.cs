using Everware.Common.Systems;
using Everware.Content.Base;
using Everware.Content.Base.Items;
using Everware.Content.Base.Tiles;
using Everware.Utils;
using Terraria.ID;

namespace Everware.Content.Meteor.Tiles;

public class ScatterstoneTile : EverTile
{
    public override bool UsesExtraTarget => true;
    public override string Texture => "Everware/Assets/Textures/Misc/Tiles/TransparentDummyTileTexture";
    public override string GlowcoatTileTexture => "Everware/Assets/Textures/Meteor/Tiles/ScatterstoneTile";
    public override void SetStaticDefaults()
    {
        base.SetStaticDefaults();
        DustType = DustID.Asphalt;
        HitSound = SoundID.Tink;
        Main.tileMerge[ModContent.TileType<CharredSoilTile>()][Type] = true;
        Main.tileLighted[Type] = true;
        AddMapEntry(new Color(55, 71, 168));
        Merge = new(
            [TileMerge.AllTiles],
            [Type], 
            Assets.Textures.Meteor.Tiles.ScatterstoneMerge.Asset) { Glow = true };
    }
    
    public override void ExtraDrawSingleTile(int i, int j)
    {
        var asset = Assets.Textures.Meteor.Tiles.ScatterstoneTile.Asset;

        int paint = Main.tile[i, j].TileColor;

        Texture2D? texture = null;

        bool useColor = paint > PaintID.None && !TryGetPaintTexture(paint, asset, out texture);

        texture ??= asset.Value;

        DrawingUtils.DrawSlopedTile(Main.spriteBatch, texture, i, j, Color.White, new Vector2(8f, 8f) - ScreenOffset);
    }
    
    public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b)
    {
        int k = 0;

        for (int l = 0; l < 4; l++)
        {
            Point p = new Point(i, j) + new Vector2(1, 0).RotatedBy(l * MathHelper.PiOver2).ToPoint();
            Tile t = Main.tile[p];

            if (t.HasTile && Main.tileSolid[t.TileType])
            {
                k++;
            }
        }

        if (k < 4)
        {
            float s1 = (float)Math.Sin((GlobalTimer.Value / 30) + (i / 4f) + (j / 6f));
            float s2 = (float)Math.Sin((GlobalTimer.Value / 30) + (i / 3f) + (j / 5f) + MathHelper.Pi);
            float s = Math.Max(s1, s2) + 0.4f;
            r = 0.3f * s;
            g = 0f;
            b = 1f * s;
        }

        g += 0.1f;
        b += 0.2f;
        
        base.ModifyLight(i, j, ref r, ref g, ref b);
    }

    public override void ExtraPostDrawEverything() { }

    public override void ExtraPreDrawEverything()
    {
        // Draw merges to the paint shader target
        DrawMergesToPaintmap();
    }

    public override void ExtraDrawToTarget()
    {
        // Draw merges to the tile shader target
        DrawMerges(true);
    }

    public override void ExtraDrawEverything()
    {
        Main.spriteBatch.End(out var sb);
        
        var effect = Assets.Effects.Meteor.ScatterstoneShine.CreateGlow();

        effect.Parameters.ShineTexture = Assets.Textures.Meteor.Tiles.ScatterstoneShine.Asset.Value;
        effect.Parameters.CrackTexture = Assets.Textures.Meteor.Tiles.ScatterstoneOverlay.Asset.Value;
        effect.Parameters.Lightmap = LightmapSystem.ScreenLightmap.Target;
        effect.Parameters.Paintmap = PaintmapSystem.TilePaintmap.Target;
        effect.Parameters.ScreenPosition = new Vector2(RoundedScreenPosition.X / ExtraTarget.Target.Width, RoundedScreenPosition.Y / ExtraTarget.Target.Height * Main.LocalPlayer.gravDir);
        effect.Parameters.ScreenResolution = ExtraTarget.Target.Size();
        effect.Parameters.ShineResolution = Assets.Textures.Meteor.Tiles.ScatterstoneShine.Asset.Size();
        effect.Parameters.ShineColor = Color.BlueViolet.ToVector4();
        effect.Parameters.CrackResolution = Assets.Textures.Meteor.Tiles.ScatterstoneOverlay.Asset.Size();

        effect.Apply();
           
        Main.spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, Main.DefaultSamplerState, null, Main.Rasterizer, effect.Shader, Main.GameViewMatrix.TransformationMatrix);
        
        Main.spriteBatch.Draw(ExtraTarget.Target, ScreenOffset, ExtraTarget.Target.Bounds, Color.White, 0f, Vector2.Zero, 1f, Main.GameViewMatrix.Effects, 0f);
        
        Main.spriteBatch.End();
        Main.spriteBatch.Begin(SpriteSortMode.Deferred, Main._multiplyBlendState, Main.DefaultSamplerState, null, Main.Rasterizer, null, Main.GameViewMatrix.ZoomMatrix);

    }
}
public class ScatterstoneItem : EverPlaceableItem
{
    public override string Texture => "Everware/Assets/Textures/Meteor/Tiles/ScatterstoneItem";
    public override int PlacementID => ModContent.TileType<ScatterstoneTile>();
}
