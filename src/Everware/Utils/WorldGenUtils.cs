using Terraria.ID;

namespace Everware.Utils;

public static class WorldGenUtils
{
    public static bool IsSquareEmpty(int x, int y, int wid, int hei)
    {
        for (int i = x; i < x + wid; i++)
        {
            for (int j = y; j < y + hei; j++)
            {
                if (Main.tile[i, j].HasTile) return false;
            }
        }

        return true;
    }
    public static bool IsSquareFull(int x, int y, int wid, int hei)
    {
        int k = 0;
        for (int i = x; i < x + wid; i++)
        {
            for (int j = y; j < y + hei; j++)
            {
                if (Main.tile[i, j].HasTile && Main.tile[i, j].Slope == SlopeType.Solid && !Main.tile[i, j].IsHalfBlock) k++;
            }
        }

        return k >= wid * hei;
    }
    public static bool SquareContains(int x, int y, int wid, int hei, ushort tileType)
    {
        int k = 0;
        for (int i = x; i < x + wid; i++)
        {
            for (int j = y; j < y + hei; j++)
            {
                if (Main.tile[i, j].HasTile && Main.tile[i,j].TileType == tileType) return true;
            }
        }

        return false;
    }
}