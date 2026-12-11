using Terraria.Enums;
using Terraria.ID;
using Terraria.ObjectData;

namespace Everware.Content.Base.Tiles;

public abstract class EverRubbleTile : EverMultitile
{
    public virtual int Frames => 5;

    public override void ExtraTileData()
    {
        TileObjectData.newTile.AnchorBottom = new AnchorData(AnchorType.SolidTile, Width, 0);
    }
    
    public override void SetStaticDefaults()
    {
        base.SetStaticDefaults();
        MineResist = 0f;
        Main.tileObsidianKill[Type] = true;
        Main.tileNoAttach[Type] = true;
    }

    public void SetFrames(int i, int j)
    {
        Tile t = Main.tile[i, j];

        int orig1 = t.TileFrameX / 18;
        int orig2 = t.TileFrameY / 18;
        
        int rand = Main.rand.Next(Frames);
        for (int k = 0; k < Width; k++)
        {
            for (int l = 0; l < Height; l++)
            {
                Tile t2 = Main.tile[i - orig1 + k, j - orig2 + l];

                t2.TileFrameX += (short)(rand * (18 * Width));
            }
        }
    }
    
    public override void PlaceInWorld(int i, int j, Item item)
    {
        base.PlaceInWorld(i, j, item);

        if (ModContent.GetModTile(Main.tile[i, j].TileType) is EverRubbleTile tile)
        {
            tile.SetFrames(i, j);
        }
    }
}