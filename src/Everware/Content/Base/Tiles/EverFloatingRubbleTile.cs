using System.Collections.Generic;
using Terraria.Enums;
using Terraria.ID;
using Terraria.ObjectData;

namespace Everware.Content.Base.Tiles;

public abstract class EverFloatingRubbleTile : EverRubbleTile
{
    public override void ExtraTileData()
    {
        TileObjectData.newTile.AnchorBottom = new AnchorData {type = AnchorType.None};
        TileObjectData.newTile.AnchorTop = new AnchorData {type = AnchorType.None};
        TileObjectData.newTile.AnchorLeft = new AnchorData {type = AnchorType.None};
        TileObjectData.newTile.AnchorRight = new AnchorData {type = AnchorType.None};
    }

    #region Floating Rubble Visuals
    public class FloatingRubbleVisual(Point tPos, Asset<Texture2D> tex, int frames, int frameNum, Asset<Texture2D> glowTex = null)
    {
        private Asset<Texture2D> Asset = tex;
        private Asset<Texture2D> GlowAsset = glowTex;
        private int FrameCount = frames;
        private int CurrentFrame = frameNum;
        public Point TilePosition = tPos;
        private Vector2 Position = tPos.ToVector2() * 16;
        private Vector2 VisualPosition = tPos.ToVector2() * 16;
        private Vector2 Nudge = Vector2.Zero;
        private Vector2 NudgeVelocity = Vector2.Zero;
        private float Rotation;

        public void Update()
        {
            foreach (Player player in Main.player)
            {
                if (player.Distance(Position + new Vector2(16, 16) - Nudge) < 45)
                    NudgeVelocity += player.velocity * 0.15f;
            }

            Nudge += NudgeVelocity;
            NudgeVelocity *= 0.9f;
            Nudge *= 0.9f;

            var oVP = VisualPosition;
            VisualPosition = Vector2.Lerp(VisualPosition, Position + Nudge, 0.2f);
            Rotation = (VisualPosition.X - oVP.X) / 10f;
        }

        public void Draw()
        {
            Rectangle fr = Asset.Frame(FrameCount, 1, CurrentFrame);
            
            Vector2 extraOffset = new Vector2(16, 2) + new Vector2((float)Math.Sin((TilePosition.Y * 10f) + (GlobalTimer.Value / 82f)), 
                (float)Math.Sin((TilePosition.X * 3f) + (GlobalTimer.Value / 45f)) * 2f);

            float extraRotation = (float)Math.Sin((TilePosition.X / 10f) + (GlobalTimer.Value / 62f)) * 0.1f;
            
            Main.EntitySpriteDraw(Asset.Value, VisualPosition - Main.screenPosition + extraOffset, fr,
                Lighting.GetColor(Position.ToTileCoordinates()), Rotation + extraRotation, fr.Size() / 2f, 1f, SpriteEffects.None);
            
            if (GlowAsset != null)
                Main.EntitySpriteDraw(GlowAsset.Value, VisualPosition - Main.screenPosition + extraOffset, fr,
                    Color.White, Rotation + extraRotation, fr.Size() / 2f, 1f, SpriteEffects.None);
        }
    }

    /// <summary>
    /// A list of all on-screen floating rubble visuals.
    /// When one of these goes far enough off-screen, it should be deleted from this list.
    /// </summary>
    private List<FloatingRubbleVisual> AllOnScreenRubbles = new();
    
    /// <summary>
    /// A list of all points which currently contain an on-screen floating rubble visual.
    /// Used for checking if an on-screen rubble exists at a specific point.
    /// Easier to sort through this than manually check every rubble's TilePosition.
    /// </summary>
    private List<Point> CoveredPoints = new();
    
    #endregion
    
    public override bool PreDraw(int i, int j, SpriteBatch spriteBatch)
    {
        return false;
    }
    public override void PostDraw(int i, int j, SpriteBatch spriteBatch) { }

    public void AddInstance(Point p)
    {
        AllOnScreenRubbles.Add(new FloatingRubbleVisual(p, Asset, Frames, Main.rand.Next(Frames), GlowmaskAsset));
        CoveredPoints.Add(p);
    }

    public void RemoveInstance(FloatingRubbleVisual v)
    {
        AllOnScreenRubbles.Remove(v);
        if (CoveredPoints.Contains(v.TilePosition)) CoveredPoints.Remove(v.TilePosition);
    }
    
    [ModSystemHooks.PostDrawTiles]
    public void DrawFloatingRubbleTiles()
    {
        Main.spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, Main.DefaultSamplerState, null, Main.Rasterizer, null, Main.GameViewMatrix.ZoomMatrix);
        foreach (FloatingRubbleVisual v in AllOnScreenRubbles)
        {
            v.Update();
            v.Draw();
        }
        Main.spriteBatch.End();
    }
    
    [ModSystemHooks.PostUpdateEverything]
    public void UpdateFloatingRubbleTiles()
    {
        if (Main.netMode != NetmodeID.Server)
        {
            // Spawn floating rubbles at points where they do not exist yet
            for (int i = -10; i < (Main.screenWidth / 16) + 10; i++)
            {
                for (int j = -10; j < (Main.screenHeight / 16) + 10; j++)
                {
                    Point p = Main.screenPosition.ToTileCoordinates() + new Point(i, j);
                    Tile t = Main.tile[p];
                    
                    if (t.TileType == Type && !CoveredPoints.Contains(p) && t.TileFrameX % (Width * 18) == 0 && t.TileFrameY == 0)
                    {
                        AddInstance(p);
                    }

                    if (t.TileType != Type && CoveredPoints.Contains(p))
                    {
                        RemoveInstance(AllOnScreenRubbles.Find(A => { return A.TilePosition == p; }));
                    }
                }
            }
        }
    }
}