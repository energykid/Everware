using System.Collections.Generic;
using Everware.Common.Systems;
using Everware.Utils;

namespace Everware.Content.Base.Tiles;

public class TileMerge(List<int> selfTiles, List<int> otherTiles, Asset<Texture2D> asset)
{
    public class MergePoint(Point point, int dir)
    {
        public Point Point = point;
        public int Direction = dir;
    }

    public static readonly Point[] Directions =
    {
        new(0, 1),
        new(0, -1),
        new(-1, 0),
        new(1, 0)
    };
    
    public const int AllTiles = -4; 
    public List<int> SelfTiles => selfTiles;
    public List<int> OtherTiles => otherTiles;
    public Asset<Texture2D> Asset => asset;
    public List<MergePoint> AllPoints = new();

    public bool Glow = false;

    public void AddPoint(Point point)
    {
        for (int i = 0; i < Directions.Length; i++)
        {
            Point a = point + Directions[i];
            if (SelfTiles.Contains(Main.tile[a].TileType) || SelfTiles.Contains(AllTiles))
            {
                for (int k = 0; k < 4; k++)
                {
                    Point b = a + Directions[k];

                    if (b.X > 2 && b.X < Main.maxTilesX - 2 && b.Y > 2 && b.Y < Main.maxTilesY - 2)
                    {
                        Tile selfTile = Main.tile[a];
                        Tile otherTile = Main.tile[b];

                        bool merge = false;

                        if (SelfTiles.Contains(selfTile.TileType) &&
                            OtherTiles.Contains(AllTiles)) merge = true;
                        if (OtherTiles.Contains(otherTile.TileType) &&
                            SelfTiles.Contains(AllTiles)) merge = true;

                        if (selfTile.TileType == otherTile.TileType) merge = false;
                        if (!selfTile.HasTile || !otherTile.HasTile) merge = false;
                        if (!Main.tileSolid[selfTile.TileType] || !Main.tileSolid[otherTile.TileType])
                            merge = false;
                        if (Main.tileFrameImportant[selfTile.TileType] || Main.tileFrameImportant[otherTile.TileType])
                            merge = false;

                        if (SelfTiles.Contains(selfTile.TileType) || merge)
                        {
                            if (OtherTiles.Contains(otherTile.TileType))
                            {
                                AllPoints.Add(new MergePoint(a, k));
                            }
                        }
                    }
                }
            }
        }
    }
    public void RemovePoint(Point point)
    {
        AllPoints.RemoveAll(A => { return A.Point == point; });
        AllPoints.RemoveAll(A => { return A.Point + Directions[A.Direction] == point; });
    }
    
    public void DrawToPaintmap(int i, int j, int k)
    {
        int frame = ((i % 3) + (j % 3)) % 3;
        Vector2 v2 = new Vector2(i * 16, j * 16);
        v2 += new Vector2(Main.screenPosition.X % 2, Main.screenPosition.Y % 2);
        int tC = Main.tile[new Point(i, j) + Directions[k]].TileColor;
        if (tC != 0)
        {
            Vector4 v4 = PaintmapSystem.PaintList[tC];
            PaintmapSystem.DrawToPaintmap(Asset.Value,
                v2 - Main.screenPosition, Asset.Frame(3, 4, frame, k),
                new Color(v4.X, v4.Y, v4.Z, v4.W), 0f, Vector2.Zero, Vector2.One);
        }
    }
    
    /// <summary>
    /// Draws a slot from the merge sheet for a tile position.
    /// </summary>
    /// <param name="i">The Y of the "other" tile.</param>
    /// <param name="j">The Y of the "self" tile.</param>
    /// <param name="k">The direction of the "other" tile from the "main" self.
    /// 0 = down.
    /// 1 = up.
    /// 2 = left.
    /// 3 = right.</param>
    public void Draw(int i, int j, int k, bool forTarget = false)
    {
        int frame = ((i % 3) + (j % 3)) % 3;
        Vector2 v2 = new Vector2(i * 16, j * 16);
        
        if (forTarget)
        {
            v2 += new Vector2(Main.screenPosition.X % 2, Main.screenPosition.Y % 2);
        }
        
        Main.EntitySpriteDraw(Asset.Value,
            v2 - Main.screenPosition, Asset.Frame(3, 4, frame, k),
            Glow ? Color.White : Lighting.GetColor(new Point(i, j)), 0f, Vector2.Zero, 1f, SpriteEffects.None);
    }
}