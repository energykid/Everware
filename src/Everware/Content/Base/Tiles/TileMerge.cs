using System.Collections.Generic;
using Everware.Utils;

namespace Everware.Content.Base.Tiles;

public class TileMerge(List<int> selfTiles, List<int> otherTiles, Asset<Texture2D> asset)
{
    public List<int> SelfTiles => selfTiles;
    public List<int> OtherTiles => otherTiles;
    public Asset<Texture2D> Asset => asset;

    public bool Glow = false;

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
    public void Draw(int i, int j, int k)
    {
        int frame = (((int)Math.Sin(i * 11.42f) * 6) % 3) + (((int)Math.Sin(j * 12.42f) * 6) % 3);
        Main.EntitySpriteDraw(Asset.Value,
            new Vector2(i * 16, j * 16) - Main.screenPosition, Asset.Frame(3, 4, frame, k),
            Glow ? Color.White : Lighting.GetColor(new Point(i, j)), 0f, Vector2.Zero, 1f, SpriteEffects.None);
    }
}