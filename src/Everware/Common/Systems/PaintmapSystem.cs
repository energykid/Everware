using System.Collections.Generic;
using Everware.Common.Colors;
using Terraria.ID;

namespace Everware.Common.Systems;

public class PaintmapSystem : ModSystem
{
    public static RenderTargetLease RawTilePaintmap;
    public static RenderTargetLease ScreenTilePaintmap;
    
    public static RenderTargetLease RawWallPaintmap;
    public static RenderTargetLease ScreenWallPaintmap;

    public static readonly int Padding = 16;

    public override void Load()
    {
        On_Main.DoDraw_WallsTilesNPCs += UpdatePaintmaps;
        
        if (Main.netMode != NetmodeID.Server)
            ThreadUtils.RunOnMainThread(() =>
            {
                RawTilePaintmap = ScreenspaceTargetProvider.Shared.Create(Main.graphics.GraphicsDevice,
                    (w, h, offW, offH) => ((offW / 16) + Padding, (offH / 16) + Padding));
                ScreenTilePaintmap = ScreenspaceTargetProvider.Shared.Create(Main.graphics.GraphicsDevice,
                    (w, h, offW, offH) => (offW, offH));
                
                RawWallPaintmap = ScreenspaceTargetProvider.Shared.Create(Main.graphics.GraphicsDevice,
                    (w, h, offW, offH) => ((offW / 16) + Padding, (offH / 16) + Padding));
                ScreenWallPaintmap = ScreenspaceTargetProvider.Shared.Create(Main.graphics.GraphicsDevice,
                    (w, h, offW, offH) => (offW, offH));
            });
    }

    public override void Unload()
    {
        On_Main.DoDraw_WallsTilesNPCs -= UpdatePaintmaps;
        
        if (Main.netMode != NetmodeID.Server)
            ThreadUtils.RunOnMainThread(() =>
            {
                RawTilePaintmap.Dispose();
                ScreenTilePaintmap.Dispose();
                
                RawWallPaintmap.Dispose();
                ScreenWallPaintmap.Dispose();
            });
    }

    private void UpdatePaintmaps(On_Main.orig_DoDraw_WallsTilesNPCs orig, Main self)
    {
        Main.spriteBatch.End(out var sb);
        using (RawTilePaintmap.Scope(preserveContents: true, clearColor: Color.Transparent))
        {
            var pixel = Assets.Textures.Misc.SinglePixel.Asset;
            Main.spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend);

            for (int i = 0; i < RawTilePaintmap.Target.Width; i++)
            {
                for (int j = 0; j < RawTilePaintmap.Target.Height; j++)
                {
                    Tile t = Main.tile[
                        (int)(Main.screenPosition.X / 16) - (Padding / 2) + i,
                        (int)(Main.screenPosition.Y / 16) - (Padding / 2) + j];

                    Vector4 v = PaintList[t.TileColor];
                    Color c = new Color(v.X, v.Y, v.Z, v.W);

                    Main.EntitySpriteDraw(pixel.Value, new Vector2(i, j), pixel.Frame(), c, 0, Vector2.Zero, 1f, SpriteEffects.None);
                }
            }

            Main.spriteBatch.End();
        }
        
        using (RawWallPaintmap.Scope(preserveContents: true, clearColor: Color.Transparent))
        {
            var pixel = Assets.Textures.Misc.SinglePixel.Asset;
            Main.spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend);

            for (int i = 0; i < RawWallPaintmap.Target.Width; i++)
            {
                for (int j = 0; j < RawWallPaintmap.Target.Height; j++)
                {
                    Tile t = Main.tile[
                        (int)(Main.screenPosition.X / 16) - (Padding / 2) + i,
                        (int)(Main.screenPosition.Y / 16) - (Padding / 2) + j];

                    Vector4 v = PaintList[t.WallColor];
                    Color c = new Color(v.X, v.Y, v.Z, v.W);

                    Main.EntitySpriteDraw(pixel.Value, new Vector2(i, j), pixel.Frame(), c, 0, Vector2.Zero, 1f, SpriteEffects.None);
                }
            }

            Main.spriteBatch.End();
        }

        using (ScreenTilePaintmap.Scope(preserveContents: true, clearColor: Color.Transparent))
        {
            Main.spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, Main.DefaultSamplerState, null, Main.Rasterizer, null, Main.GameViewMatrix.EffectMatrix);

            Vector2 drawPosition = new Vector2((Padding / 2) * -16);
            drawPosition += new Vector2(-Main.screenPosition.X % 16f, -Main.screenPosition.Y % 16f);
            drawPosition += new Vector2(Main.screenPosition.X % 2, Main.screenPosition.Y % 2);

            Main.EntitySpriteDraw(RawTilePaintmap.Target, drawPosition, RawTilePaintmap.Target.Bounds, Color.White, 0f, Vector2.Zero, 16f, SpriteEffects.None);

            Main.spriteBatch.End();
        }

        using (ScreenWallPaintmap.Scope(preserveContents: true, clearColor: Color.Transparent))
        {
            Main.spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, Main.DefaultSamplerState, null, Main.Rasterizer, null, Main.GameViewMatrix.EffectMatrix);

            Vector2 drawPosition = new Vector2((Padding / 2) * -16);
            drawPosition += new Vector2(-Main.screenPosition.X % 16f, -Main.screenPosition.Y % 16f);
            drawPosition += new Vector2(Main.screenPosition.X % 2, Main.screenPosition.Y % 2);
            
            Main.EntitySpriteDraw(RawWallPaintmap.Target, drawPosition, RawWallPaintmap.Target.Bounds, Color.White, 0f, Vector2.Zero, 16f, SpriteEffects.None);

            Main.spriteBatch.End();
        }
        Main.spriteBatch.Begin(sb);
        orig(self);
    }

    /// <summary>
    /// In the paintmap shader functions, hue is the "target value",
    /// and saturation is, rather than how saturated the color is,
    /// how "close" to the target value the hue will be changed.
    /// This allows deep paints to be properly represented by higher saturation values.
    ///
    /// Lightness is used for gray paints. If the saturation is equal to zero,
    /// the value of the output color will be changed via the distance between 
    /// the lightness of the input color and 0.5.
    /// 
    /// If the saturation is more than 0 (i.e. not gray),
    /// then it will instead be used to represent special paints such as negative, echo and illuminant.
    /// TODO: check and make sure this documentation is accurate once I've ironed out the shader itself.
    /// </summary>
    public static readonly Vector4 Decreased = new(1f, 1f, 1f, 0.65f);
    
    public static readonly List<Vector4> PaintList =
    [
        Color.Transparent.ToVector4(),
        Color.Red.ToHslWithAlpha() * Decreased,
        Color.Orange.ToHslWithAlpha() * Decreased,
        Color.Yellow.ToHslWithAlpha() * Decreased,
        Color.GreenYellow.ToHslWithAlpha() * Decreased,
        Color.Lime.ToHslWithAlpha() * Decreased,
        Color.MediumAquamarine.ToHslWithAlpha() * Decreased,
        Color.DarkTurquoise.ToHslWithAlpha() * Decreased,
        Color.DodgerBlue.ToHslWithAlpha() * Decreased,
        Color.Blue.ToHslWithAlpha() * Decreased,
        Color.Purple.ToHslWithAlpha() * Decreased,
        Color.MediumVioletRed.ToHslWithAlpha() * Decreased,
        Color.HotPink.ToHslWithAlpha() * Decreased,
        // Deep paints begin here
        Color.Red.ToHslWithAlpha(), 
        Color.Orange.ToHslWithAlpha(),
        Color.Yellow.ToHslWithAlpha(),
        Color.GreenYellow.ToHslWithAlpha(),
        Color.Lime.ToHslWithAlpha(),
        Color.MediumAquamarine.ToHslWithAlpha(),
        Color.DarkTurquoise.ToHslWithAlpha(),
        Color.DodgerBlue.ToHslWithAlpha(),
        Color.Blue.ToHslWithAlpha(),
        Color.Purple.ToHslWithAlpha(),
        Color.MediumVioletRed.ToHslWithAlpha(),
        Color.HotPink.ToHslWithAlpha(),
        
        new Color(0.15f, 0.15f, 0.15f, 1f).ToHslWithAlpha(), // Black
        new Color(0.85f, 0.85f, 0.85f, 1f).ToHslWithAlpha(), // White
        new Color(0.5f, 0.5f, 0.5f, 1f).ToHslWithAlpha(), // Gray
        Color.SaddleBrown.ToHslWithAlpha() * Decreased,
        new Color(0.005f, 0.005f, 0.005f, 1f).ToHslWithAlpha(), // Shadow,
        
        new Color(1f, 1f, 1f, 0.1f).ToVector4(), // Illuminant
        new Color(1f, 1f, 1f, 0.1f).ToVector4() // Old_Illuminant (there is a copy of illuminant for some reason)
    ];
}
