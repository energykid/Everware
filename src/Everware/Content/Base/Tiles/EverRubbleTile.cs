using Terraria.ID;

namespace Everware.Content.Base.Tiles;

public abstract class EverRubbleTile : EverMultitile
{
    public virtual int Frames => 5;

    public override void SetStaticDefaults()
    {
        base.SetStaticDefaults();
        MineResist = 0f;
        Main.tileObsidianKill[Type] = true;
    }

    public override void PlaceInWorld(int i, int j, Item item)
    {
        base.PlaceInWorld(i, j, item);
        Tile t = Main.tile[i, j];

        int orig1 = t.TileFrameX / 18;
        int orig2 = t.TileFrameY / 18;
        
        int rand = (i % Frames);
        //if (item.type == ItemID.None)
        {
            for (int k = 0; k < Width; k++)
            {
                for (int l = 0; l < Height; l++)
                {
                    Tile t2 = Main.tile[i - orig1 + k, j - orig2 + l];
                    
                    t2.TileFrameX += (short)(rand * (18 * Width));
                }
            }
        }
    }
}