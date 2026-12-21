using Everware.Common.Systems;
using Everware.Utils;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using Terraria.ID;

namespace Everware.Content.Base.Tiles;

public abstract class EverTile : ModTile
{
    public virtual string GlowmaskTexture => "";
    public Asset<Texture2D> GlowmaskAsset;

    public virtual Color MapColor => Color.Transparent;

    public TileMerge? Merge = null;
    
    #region Paint
    private readonly Dictionary<int, EverTileRenderTargetHolder> paintCache = [];

    internal class EverTileRenderTargetHolder(int paintColor, Asset<Texture2D> asset, int copySettingsFrom = -1) : TilePaintSystemV2.ARenderTargetHolder
    {
        public int PaintColor = paintColor;

        public TreePaintingSettings PaintSettings = TreePaintSystemData.GetTileSettings(copySettingsFrom, 0);

        public Asset<Texture2D> Texture = asset;

        public override void Prepare()
        {
            Texture.Wait();

            PrepareTextureIfNecessary(Texture.Value);
        }

        public override void PrepareShader()
        {
            PrepareShader(PaintColor, PaintSettings);
        }
    }

    public bool TryGetPaintTexture(
        int paintColor,
        Asset<Texture2D> asset,
        [NotNullWhen(true)] out Texture2D? texture
    )
    {
        texture = null;

        if (paintCache.TryGetValue(paintColor, out EverTileRenderTargetHolder? holder) &&
            holder.IsReady)
        {
            texture = holder.Target;

            return true;
        }

        var newHolder = new EverTileRenderTargetHolder(paintColor, asset);

        paintCache[paintColor] = newHolder;

        Main.instance.TilePaintSystem._requests.Add(newHolder);

        return false;
    }
    #endregion

    /// <summary>
    /// For making sure glowcoats don't appear invisible when using dummy tile textures.
    /// Set to a value if you want glowcoats to draw a different texture for the outline.
    /// </summary>
    public virtual string GlowcoatTileTexture => "";

    public virtual bool HasGlowcoatTileTexture => false;
    
    #region Targets
    public static RenderTargetLease ExtraTarget;
    #endregion
    
    public override void Load()
    {
        if (Main.netMode != NetmodeID.Server)
        {
            Asset = ModContent.Request<Texture2D>(Texture);
            if (GlowmaskTexture != "")
                GlowmaskAsset = ModContent.Request<Texture2D>(GlowmaskTexture);
        }

        if (Main.netMode != NetmodeID.Server)
            ThreadUtils.RunOnMainThread(() =>
            {
                ExtraTarget = ScreenspaceTargetProvider.Shared.Create(Main.graphics.GraphicsDevice, (w, h, offW, offH) => (offW, offH));
            });

        On_WorldGen.KillTile += UpdateMerge_KillTile;
        
        On_Main.DoDraw_UpdateCameraPosition += DrawPaint;
        On_Main.DoDraw_Tiles_Solid += DrawExtraTarget;
    }

    private void UpdateMerge_KillTile(On_WorldGen.orig_KillTile orig, int i, int j, bool fail, bool effectOnly, bool noItem)
    {
        orig(i, j, fail, effectOnly, noItem);
        if (!effectOnly && !fail)
        {
            if (Merge != null)
            {
                Merge.RemovePoint(new Point(i, j));
            }
        }
    }

    private void DrawPaint(On_Main.orig_DoDraw_UpdateCameraPosition orig)
    {
        orig();
        if (!Main.gameMenu)
            ExtraPreDrawEverything();
    }

    public override void Unload()
    {
        if (Main.netMode != NetmodeID.Server)
            ThreadUtils.RunOnMainThread(() =>
            {
                ExtraTarget.Dispose();
            });

        On_Main.DoDraw_Tiles_Solid -= DrawExtraTarget;
        On_Main.DoDraw_UpdateCameraPosition -= DrawPaint;
    }

    public Asset<Texture2D> Asset;
    public virtual bool UsesExtraTarget => false;

    public override void SetStaticDefaults()
    {
        Main.tileBlendAll[Type] = true;
        Main.tileSolid[Type] = true;
        Main.tileBlockLight[Type] = true;
        if (MapColor != Color.Transparent)
            AddMapEntry(MapColor);
    }

    public static Vector2 MoreDrawOffset => Main.drawToScreen ? Vector2.Zero : new Vector2(Main.offScreenRange, Main.offScreenRange);

    /// <summary>
    /// Calls once per tile of this type when UsesExtraDrawing is enabled. 
    /// Draws to ExtraTarget, a RenderTargetLease.
    /// Override this to draw to ExtraTarget differently.
    /// </summary>
    /// <param name="i"></param>
    /// <param name="j"></param>
    public virtual void ExtraDrawSingleTile(int i, int j)
    {
        DrawingUtils.DrawSlopedTile(Main.spriteBatch, Asset, i, j, Color.White, new Vector2(16) - ScreenOffset);
    }

    public virtual void ExtraPreDrawEverything()
    {
        
    }
    
    public virtual void ExtraDrawToTarget()
    {

    }
    
    /// <summary>
    /// Calls once per type when UsesExtraDrawing is enabled.
    /// Used to draw full-screen shaders on tiles.
    /// Override this to draw ExtraTarget.Target differently.
    /// </summary>
    /// <param name="i"></param>
    /// <param name="j"></param>
    /// <param name="spriteBatch"></param>
    public virtual void ExtraDrawEverything()
    {
        Main.spriteBatch.Draw(ExtraTarget.Target, ScreenOffset, ExtraTarget.Target.Bounds, Color.White, 0f, Vector2.Zero, 1f, Main.GameViewMatrix.Effects, 0f);
    }

    /// <summary>
    /// Calls once per type when UsesExtraDrawing is enabled.
    /// Used to draw extra things after ExtraTarget is drawn in full.
    /// </summary>
    public virtual void ExtraPostDrawEverything()
    {
        DrawMerges();
    }

    public void DrawMergesToPaintmap()
    {
        DrawMerges(forTarget: true, paint: true);
    }
    public void DrawMerges(bool forTarget = false, bool paint = false)
    {
        if (Merge != null)
        {
            foreach (var pt in Merge.AllPoints)
            {
                if (!paint)
                    Merge.Draw(pt.Point.X, pt.Point.Y, pt.Direction, forTarget);
                else
                    Merge.DrawToPaintmap(pt.Point.X, pt.Point.Y, pt.Direction);
            }
        }
    }

    public override void DrawEffects(int i, int j, SpriteBatch spriteBatch, ref TileDrawInfo drawData)
    {
        base.DrawEffects(i, j, spriteBatch, ref drawData);
        if (Merge != null && Merge.AllPoints.FirstOrDefault(A => { return A.Point == new Point(i, j); }, null) == null)
        {
            Merge.AddPoint(new Point(i, j));
        }
    }

    public override void PlaceInWorld(int i, int j, Item item)
    {
        if (Merge != null)
        {
            Merge.AddPoint(new Point(i, j));
        }

        base.PlaceInWorld(i, j, item);
    }

    public Vector2 RoundedScreenPosition;
    public Vector2 ScreenOffset;

    private void DrawExtraTarget(On_Main.orig_DoDraw_Tiles_Solid orig, Main self)
    {
        orig(self);
        
        if (UsesExtraTarget)
        {
            RoundedScreenPosition = Main.screenPosition;

            if (RoundedScreenPosition.X % 2 >= 1) RoundedScreenPosition.X -= 1;
            if (RoundedScreenPosition.Y % 2 >= 1) RoundedScreenPosition.Y -= 1;

            ScreenOffset = RoundedScreenPosition - Main.screenPosition;

            using (ExtraTarget.Scope(clearColor: Color.Transparent))
            {
                Vector2 padding = DrawingUtils.TilemapPadding();
                
                Main.spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, Main.DefaultSamplerState, null, Main.Rasterizer, null, Main.GameViewMatrix.EffectMatrix);
                
                for (int i = -16 - (int)padding.X; i < (Main.screenWidth / 16) + 16 + (int)padding.X; i++)
                {
                    for (int j = -16 - (int)padding.Y; j < (Main.screenHeight / 16) + 16 + (int)padding.Y; j++)
                    {
                        Point topLeft = (Main.screenPosition / 16).ToPoint();

                        Point a = new Point(Math.Clamp(topLeft.X + i, 0, Main.maxTilesX), Math.Clamp(topLeft.Y + j, 0, Main.maxTilesY));

                        if (Main.tile[a].TileType == Type)
                        {
                            ExtraDrawSingleTile(a.X, a.Y);
                        }
                    }
                }
                
                ExtraDrawToTarget();
                
                Main.spriteBatch.End();
            }

            Main.spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, Main.DefaultSamplerState, null, Main.Rasterizer, null, Main.GameViewMatrix.TransformationMatrix);
            ExtraDrawEverything();
            ExtraPostDrawEverything();
            Main.spriteBatch.End();
        }
    }

    public override void PostDraw(int i, int j, SpriteBatch spriteBatch)
    {
        if (GlowmaskTexture != "" && GlowmaskAsset.Value != null)
        {
            var asset = GlowmaskAsset;

            int paint = Main.tile[i, j].TileColor;

            Texture2D? texture = null;

            bool useColor = paint > PaintID.None && !TryGetPaintTexture(paint, asset, out texture);

            texture ??= asset.Value;
            
            if (useColor)
                DrawingUtils.DrawSlopedTile(spriteBatch, texture, i, j, Color.White, new Vector2(200, 200));
            else
                DrawingUtils.DrawSlopedTile(spriteBatch, GlowmaskAsset, i, j, Color.White, new Vector2(200, 200));
        }
    }
}
