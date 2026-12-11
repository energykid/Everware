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
}