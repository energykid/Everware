using System.Collections.Generic;
using Everware.Common.Colors;
using Everware.Core;
using Terraria.ID;

namespace Everware.Common.Systems;

public class PaintmapSystem : ModSystem
{
    public static RenderTargetLease TilePaintmap;
    
    public static RenderTargetLease WallPaintmap;

    public static readonly int Padding = 16;

    public override void Load()
    {
        On_Main.DoDraw_UpdateCameraPosition += UpdatePaintmaps;

        if (Main.netMode != NetmodeID.Server)
            ThreadUtils.RunOnMainThread(() =>
            {
                TilePaintmap = ScreenspaceTargetProvider.Shared.Create(Main.graphics.GraphicsDevice,
                    (w, h, offW, offH) => (offW, offH));
                
                WallPaintmap = ScreenspaceTargetProvider.Shared.Create(Main.graphics.GraphicsDevice,
                    (w, h, offW, offH) => (offW, offH));
            });
    }

    private void UpdatePaintmaps(On_Main.orig_DoDraw_UpdateCameraPosition orig)
    {
        orig();
        if (!Main.gameMenu)
        {
            using (TilePaintmap.Scope(preserveContents: true, clearColor: Color.Transparent))
            {
                var pixel = Assets.Textures.Misc.SinglePixel.Asset;

                var shd = Assets.Effects.Misc.PaintTextureSolid.CreateColorEffect();
            
                Main.spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, Main.DefaultSamplerState, null, Main.Rasterizer, shd.Shader, Main.GameViewMatrix.ZoomMatrix);
            
                for (int i = 0; i <= TilePaintmap.Target.Width / 16; i++)
                {
                    for (int j = 0; j <= TilePaintmap.Target.Height / 16; j++)
                    {
                        Tile t = Main.tile[
                            (int)(Main.screenPosition.X / 16) - (Padding / 2) + i,
                            (int)(Main.screenPosition.Y / 16) - (Padding / 2) + j];

                        if (t.TileColor != 0)
                        {
                            Vector4 v = PaintList[t.TileColor];
                            Color c = new Color(v.X, v.Y, v.Z, v.W);

                            Vector2 drawPosition = new Vector2((Padding / 2f) * -16);
                            drawPosition += new Vector2(-Main.screenPosition.X % 16f, -Main.screenPosition.Y % 16f);
                            drawPosition += new Vector2(Main.screenPosition.X % 2, Main.screenPosition.Y % 2);

                            Main.EntitySpriteDraw(pixel.Value, drawPosition + new Vector2(i * 16, j * 16), pixel.Frame(), c, 0,
                                Vector2.Zero, 16f, SpriteEffects.None);
                        }
                    }
                }

                foreach (DeferredSprite spr in PaintDraws)
                {
                    Main.EntitySpriteDraw(spr.sprite, spr.position, spr.sourceRectangle, spr.color, spr.rotation, spr.origin, spr.scale, spr.spriteEffects);
                }
            
                Main.spriteBatch.End();
            }
        
            PaintDraws.Clear();
        }
    }

    public override void Unload()
    {
        On_Main.DoDraw_UpdateCameraPosition -= UpdatePaintmaps;
        
        if (Main.netMode != NetmodeID.Server)
            ThreadUtils.RunOnMainThread(() =>
            {
                TilePaintmap.Dispose();
                
                WallPaintmap.Dispose();
            });
    }

    private void UpdatePaintmaps(On_Main.orig_DoDraw_WallsTilesNPCs orig, Main self)
    {
        Main.spriteBatch.End(out var sb);
        
        
        orig(self);
    }

    /// <summary>
    /// In the paintmap shader functions, instead of changing the color directly, I pass in the HSL values below as RGB.
    /// Then, I take the hue of the tile's texture and change it to the hue of the paint color.
    ///
    /// TODO: Use the saturation value in the paintmap to differentiate between normal and deep paints.
    /// TODO: Cause a saturation value of zero to properly indicate grayscale and enable a lightness change instead.
    /// TODO: Use alpha values above 0 and below 1 to denote coatings. (>0.5 = Illuminant, <0.5 = Echo)
    /// </summary>
    public static readonly Vector4 Decreased = new(1f, 1f, 1f, 1f);
    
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
        new Color(0.005f, 0.005f, 0.005f, 1f).ToHslWithAlpha(), // Shadow
        
        new Color(1f, 1f, 1f, 0.1f).ToVector4(), // Illuminant
        new Color(1f, 1f, 1f, 0.1f).ToVector4()  // Old_Illuminant
                                                            // (there is a copy of illuminant in vanilla source for some reason)
    ];

    public static List<DeferredSprite> PaintDraws = new();
    
    public static void DrawToPaintmap(Texture2D sprite, Vector2 position, Rectangle sourceRectangle, Color color, float rotation, Vector2 origin, Vector2 scale, SpriteEffects spriteEffect = SpriteEffects.None)
    {
        DeferredSprite draw = new DeferredSprite
        {
            sprite = sprite,
            position = position,
            sourceRectangle = sourceRectangle,
            color = color,
            origin = origin,
            rotation = rotation,
            scale = scale,
            spriteEffects = spriteEffect
        };

        PaintDraws.Add(draw);
    }
}
