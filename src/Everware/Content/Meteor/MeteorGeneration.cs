using Everware.Content.Base.World;
using Everware.Content.Meteor.Tiles;
using Everware.Utils;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Everware.Common.Systems;
using Everware.Content.Base.Tiles;
using Everware.Content.Meteor.Tiles.Rubble;
using Terraria.ID;
using Terraria.WorldBuilding;
using static Everware.Utils.PathfindingUtils;

namespace Everware.Content.Meteor;

public class MeteorGeneration
{
    public static readonly int SizeX = 125;
    public static readonly int SizeY = 60;
    public static readonly int CharredSoilWall = ModContent.WallType<CharredSoilWall>();
    public static readonly int CharredSoil = ModContent.TileType<CharredSoilTile>();
    public static readonly int StarCrossedGrass = ModContent.TileType<StarCrossedGrassTile>();
    public static readonly int StarCrossedFoliage = ModContent.TileType<StarCrossedFoliage>();
    public static readonly int CharredStone = ModContent.TileType<CharredStoneTile>();
    public static readonly int Scatterstone = ModContent.TileType<ScatterstoneTile>();
    public static readonly int MagicStone = ModContent.TileType<MagicStoneTile>();
    public static readonly int MeteoriteOre = ModContent.TileType<Meteorite>();
    public static List<int> BlacklistedBlocks => [
        TileID.BlueDungeonBrick,
        TileID.PinkDungeonBrick,
        TileID.GreenDungeonBrick,
        TileID.LivingWood,
        TileID.LeafBlock,
        TileID.Platforms,
        TileID.Books,
        TileID.BooksEcho,
        TileID.ClosedDoor,
        TileID.OpenDoor
    ];
    public static void GenerateWholeSite(Point position)
    {
        Thread thread = new Thread(() =>
        {
            GenerateCrater(position.Grounded());
            GeneratePointZero(position.Grounded());
        })
        {
            IsBackground = true,
        };
        thread.Start();
    }
    public static void GenerateCrater(Point pt)
    {
        float impression1 = 0.05f;
        float impression2 = 0.15f;

        pt = pt.Grounded();

        int Border = 5;

        TileUtils.Buffer[,] tiles = new TileUtils.Buffer[Main.maxTilesX, Main.maxTilesY];

        for (int i = -SizeX - Border; i <= SizeX + Border; i++)
        {
            for (int j = -SizeY - Border; j <= SizeY + Border; j++)
            {
                Tile t = Main.tile[pt.X + i, pt.Y + j];
                tiles[pt.X + i, pt.Y + j] = new TileUtils.Buffer(
                    t.HasTile ? t.TileType : -1,
                    t.WallType,
                    t.TileFrameX, t.TileFrameY,
                    t.WallFrameX, t.WallFrameY,
                    t.Slope,
                    t.IsHalfBlock);
            }
        }

        for (int i = -SizeX; i <= SizeX; i++)
        {
            float x = 0;

            x = Easing.KeyFloat(i, -30, -13, 0, 12, Easing.InExpo, x);
            x = Easing.KeyFloat(i, -13, 13, 12, 12, Easing.InOutExpo, x);
            x = Easing.KeyFloat(i, 13, 30, 12, 0, Easing.OutExpo, x);

            for (float j = -SizeY; j <= SizeY + x; j++)
            {
                Point pt1 = new(pt.X + i, pt.Y + (int)j);
                Point pt2 = new(pt.X + i, pt.Y + (int)(j - x));

                if (j + SizeX > x + 6)
                    ReplaceTile(tiles[pt2.X, pt2.Y], pt1, pt);
            }
        }

        for (int j = -SizeY - Border; j <= SizeY + Border + 40; j++)
        {
            for (int i = -SizeX - Border; i <= SizeX + Border; i++)
            {
                WorldGen.TileFrame(pt.X + i, pt.Y + j, true, noBreak: true);
                Tile.SmoothSlope(pt.X + i, pt.Y + j, sync: true);
            }
        }
    }
    public static void GeneratePointZero(Point pt)
    {
        new Shapes.Circle(35).Perform(pt, Actions.Chain(
            new CustomGenActions.SetCharredSoil(),
            new Actions.Smooth(true)
        ));

        new Shapes.Slime(20, 0.06, WorldGen.genRand.NextFloat(0.2f, 0.7f)).Perform((pt + new Point(15, 0)).Grounded() + new Point(0, 3), Actions.Chain(
            new CustomGenActions.SetMeteorFromGrass(),
            new Actions.Smooth(true)
        ));

        new Shapes.Slime(20, 0.06, WorldGen.genRand.NextFloat(0.2f, 0.7f)).Perform((pt + new Point(-15, 0)).Grounded() + new Point(0, 3), Actions.Chain(
            new CustomGenActions.SetMeteorFromGrass(),
            new Actions.Smooth(true)
        ));
        
        GenerateMeteor(pt);

        PlaceRubble();
    }

    public static void PlacePrism(int x, int y, int wid, int height, int direction, int div = 1, int horizontality = 0)
    {
        ushort Tile = (ushort)Scatterstone;
        ushort StoneTile = (ushort)CharredStone;
        ushort MagicStoneTile = (ushort)MagicStone;
        
        PlaceRectangle(x, y, WorldGen.genRand.Next(6, 9) / div, WorldGen.genRand.Next(7, 13) + (height * 2) / div, 3, WorldGen.genRand.Next(3, 6) - horizontality, direction, Tile);
        
        bool r = WorldGen.genRand.NextBool();
        PlaceRectangle(x + (r ? -direction * 5 : direction * 5), y, WorldGen.genRand.Next(3, 6) / div, (WorldGen.genRand.Next(3, 4) + height) / div, 2, r ? WorldGen.genRand.Next(6, 12) - horizontality : WorldGen.genRand.Next(1, 3), direction, Tile);

        int w = 8;
        for (int i = -w; i <= w; i += 4)
        {
            PlaceRectangle(x + i, y + WorldGen.genRand.Next(-2, 1), WorldGen.genRand.Next(3, 6) / div, WorldGen.genRand.Next(1, 4) / div, WorldGen.genRand.NextBool() ? 1 : 2, WorldGen.genRand.Next(1, 10), direction, MagicStoneTile);
        }

        new Shapes.Slime(15 / div, 1f, 0.7f).Perform(new Point(x, y + (9 / div)),
            new CustomGenActions.SetCharredStone());
        
        void PlaceRectangle(int xx, int yy, int wid, int hei, int topInterval, int sideInterval, int direction, ushort tileType)
        {
            int topY = yy;
            int topX = xx;
            for (int j = 0; j >= -hei; j--)
            {
                int widthStart = -(wid / 2);
                widthStart -= direction * (j / sideInterval);

                if (j % sideInterval == 0)
                {
                    new Shapes.Rectangle(new Rectangle(widthStart, j, wid, sideInterval + 2)).Perform(new Point(xx, yy - sideInterval),
                        new CustomGenActions.SetTileFromNoneReplaceGrass(tileType, (ushort)StarCrossedGrass));
                    
                    topY = j;
                    topX = widthStart;
                    topX += (wid / 2);
                }
            }

            float k = 0f;
            for (int ii = (-wid / 2) * direction; ii != (wid / 2) * direction; ii += direction)
            {
                int xoff = direction;
                
                if (k % 1f >= 0.5f)
                {
                    if (!Main.tile[xx + xoff + topX + ii, yy - sideInterval + topY - (int)k - 1].HasTile)
                    {
                        WorldGen.PlaceTile(xx + xoff + topX + ii, yy - sideInterval + topY - (int)k - 1, tileType, true);
                        
                        Main.tile[xx + xoff + topX + ii, yy - sideInterval + topY - (int)k - 1].halfBrick(true);
                    }
                }
                
                k += (float)(1f / topInterval);
                
                for (int j = 0; j < k; j++)
                {
                    WorldGen.PlaceTile(xx + xoff + topX + ii, yy - sideInterval + topY - j, tileType, true);
                }
            }
        }
    }

    public static void PlaceRubble()
    {
        // Floating rubble
        for (int k = 0; k < 30; k++)
        {
            Vector2 baseSpot = MeteorLanding.MeteorPosition.ToWorldCoordinates() + new Vector2(WorldGen.genRand.NextFloat(-1600, 1600), WorldGen.genRand.NextFloat(-1000, 500));
            baseSpot = baseSpot.Grounded();

            bool shouldPlace = Main.tile[baseSpot.ToTileCoordinates() + new Point(0, 2)].TileType == ModContent.TileType<CharredSoilTile>();

            if (shouldPlace)
            {
                baseSpot += new Vector2(0, -WorldGen.genRand.NextFloat(30, 90));
            
                Point spot = baseSpot.ToTileCoordinates();
                if (WorldGenUtils.IsSquareEmpty(spot.X, spot.Y, 2, 2))
                {
                    WorldGen.PlaceObject(spot.X, spot.Y, ModContent.TileType<MeteorFloatingRubble>(), true);
                }
            }
        }

        // Grounded rubble (3x2)
        for (int k = 0; k < 10; k++)
        {
            Point spot = MeteorLanding.MeteorPosition + new Point(WorldGen.genRand.Next(-90, 90), WorldGen.genRand.Next(-50, 10));
            spot = spot.Grounded();

            while (Main.tile[spot.X, spot.Y + 1].HasTile && Main.tileSolid[Main.tile[spot.X, spot.Y + 1].TileType])
            {
                spot.Y--;
            }

            if (WorldGenUtils.IsSquareEmpty(spot.X, spot.Y, 3, 2) && WorldGenUtils.IsSquareFull(spot.X, spot.Y + 2, 3, 1) && RegionEligibleForRubble(spot.X, spot.Y + 2, 3, 2))
                WorldGen.PlaceObject(spot.X, spot.Y + 1, ModContent.TileType<MeteoriteRubbleTile3x2>(), true);
        }
        // Grounded rubble (2x2)
        for (int k = 0; k < 15; k++)
        {
            Point spot = MeteorLanding.MeteorPosition + new Point(WorldGen.genRand.Next(-105, 105), WorldGen.genRand.Next(-50, 10));
            spot = spot.Grounded();

            while (Main.tile[spot.X, spot.Y + 1].HasTile && Main.tileSolid[Main.tile[spot.X, spot.Y + 1].TileType])
            {
                spot.Y--;
            }

            if (WorldGenUtils.IsSquareEmpty(spot.X, spot.Y, 2, 2) && WorldGenUtils.IsSquareFull(spot.X, spot.Y + 2, 2, 1) && RegionEligibleForRubble(spot.X, spot.Y + 2, 2, 2))
                WorldGen.PlaceObject(spot.X, spot.Y + 1, Main.rand.NextBool() ? ModContent.TileType<CharredStoneRubbleTile2x2>() : ModContent.TileType<MagicStoneRubbleTile2x2>(), true);
        }
        // Grounded rubble (1x2)
        for (int k = 0; k < 20; k++)
        {
            Point spot = MeteorLanding.MeteorPosition + new Point(WorldGen.genRand.Next(-115, 115), WorldGen.genRand.Next(-50, 10));
            spot = spot.Grounded();

            while (Main.tile[spot.X, spot.Y + 1].HasTile && Main.tileSolid[Main.tile[spot.X, spot.Y + 1].TileType])
            {
                spot.Y--;
            }

            if (WorldGenUtils.IsSquareEmpty(spot.X, spot.Y, 1, 2) && RegionEligibleForRubble(spot.X, spot.Y + 2, 1, 2))
                WorldGen.PlaceObject(spot.X, spot.Y + 1, Main.rand.NextBool() ? ModContent.TileType<CharredStoneRubbleTile1x2>() : ModContent.TileType<MeteoriteRubbleTile1x2>(), true);
        }

        bool RegionEligibleForRubble(int x, int y, int wid, int hei)
        {
            return !WorldGenUtils.SquareContains(x, y, wid, hei, (ushort)MeteoriteOre) && !WorldGenUtils.SquareContains(x, y, wid, hei, (ushort)MagicStone) && !WorldGenUtils.SquareContains(x, y, wid, hei, (ushort)Scatterstone);
        }
    }
    public static void GenerateMeteor(Point pt)
    {
        pt = pt.Grounded();

        Point[] pts = new Point[4]
        {
            pt + new Point(-47, 0),
            pt + new Point(47, 0),
            pt + new Point(-32, 0),
            pt + new Point(32, 0)
        };

        for (int i = 0; i < pts.Length; i++)
        {
            Point p = pts[i].Grounded();
            p.Y -= 20;
            p = p.Grounded();
            p.Y += 6;
            PlacePrism(p.X, p.Y, i < 2 ? 10 : 6, i < 2 ? 5 : 3, i % 2 == 0 ? -1 : 1, horizontality: i < 2 ? 0 : 2);
        }
        
        pt = pt.Grounded();
        
        new Shapes.Slime(20, 1, 1.2).Perform(pt - new Point(0, 10), Actions.Chain(
            new CustomGenActions.SetTileFromNone((ushort)MeteoriteOre),
            new Actions.Smooth(true)
        ));
        new Shapes.Slime(20, 1.5, 0.8).Perform(pt + new Point(0, 16), Actions.Chain(
            new CustomGenActions.SetTileFromNone((ushort)CharredSoil),
            new Actions.Smooth(true)
        ));
    }
    public static void ReplaceTile(TileUtils.Buffer buffer, Point to, Point center)
    {
        int tt1 = buffer.TileType;
        int tt = buffer.TileType;
        int ww = buffer.WallType;

        bool bb = true;

        Vector2 v = to.ToVector2();
        v.Y = MathHelper.Lerp(v.Y, center.ToVector2().Y, -0.75f);
        float k = 1f + (float)(Math.Sin(v.AngleTo(center.ToVector2()) * MathHelper.TwoPi) * 0.1f);
        if (v.Distance(center.ToVector2()) < SizeX * k)
        {
            if (v.Distance(center.ToVector2()) > ((SizeX * k) - 6)) bb = WorldGen.genRand.NextBool((int)(1 + (v.Distance(center.ToVector2()) - ((SizeX * k) - 6))));

            if (bb)
            {
                if (tt != -1)
                {
                    if (!BlacklistedBlocks.Contains(tt1)) tt = CharredSoil;
                    if (TileID.Sets.Grass[tt1] || tt1 == TileID.JungleGrass) tt = StarCrossedGrass;
                    if (TileID.Sets.Stone[tt1]) tt = CharredStone;

                    if (!Main.tileSolid[tt1])
                        tt = -1;
                    else
                        if (TileID.Sets.IsATreeTrunk[tt1] || tt1 == TileID.LargePiles || tt1 == TileID.LargePiles2 || tt1 == TileID.SmallPiles || tt1 == TileID.Sunflower) tt = -1;
                }

                if (ww != WallID.None) ww = CharredSoilWall;
            }
        }

        Tile t = Main.tile[to];
        if (tt != -1)
        {
            t.TileType = (ushort)tt;
            t.TileFrameX = (short)buffer.FrameX;
            t.TileFrameY = (short)buffer.FrameY;
            t.halfBrick(buffer.HalfTile);
            t.slope((byte)buffer.Slope);
        }
        else
        {
            t.HasTile = false;
        }
        t.WallType = (ushort)ww;
        t.wallFrameX((short)buffer.WallFrameX);
        t.wallFrameY((short)buffer.WallFrameY);
        t.LiquidAmount = 0;
    }
    public static bool CanMeteorSpawnHere(Point p)
    {
        bool b = true;
        TileCheck check = new TileCheck(new Rectangle(p.X - 160, p.Y - 20, 320, 40));
        for (int k = 0; k < BlacklistedBlocks.Count; k++)
        {
            if (check.IsTileInside(BlacklistedBlocks[k])) b = false;
        }
        if (check.IsCriteriaMetInside(Tile => { return Main.wallHouse[Tile.WallType] || TileID.Sets.CountsAsPylon.Contains(Tile.TileType); }))
        {
            b = true;
        }
        return b;
    }
    public static Point GetMeteorPosition(int numChecks = 10, int minDist = 50, int maxDist = 250, bool fromLeft = true)
    {
        Point p = new Point(Main.maxTilesX / 2, (int)Main.worldSurface - 200).Grounded();
        Point refP = new Point(p.X, p.Y);

        for (int j = 0; j < 10; j++)
        {
            for (int i = 0; i <= numChecks; i++)
            {
                if (i < numChecks)
                {
                    refP = new Point(p.X, p.Y)
                    {
                        X = (int)MathHelper.Lerp(0, Main.maxTilesX, (float)i / numChecks)
                    };
                    if (!fromLeft)
                    {
                        refP.X = (int)MathHelper.Lerp(Main.maxTilesX, 0, (float)i / numChecks);
                    }
                    refP.X += WorldGen.genRand.Next(-50, 50);
                    if (Math.Abs(refP.X - p.X) > minDist && Math.Abs(refP.X - p.X) < maxDist)
                    {
                        refP = refP.Grounded();

                        int slope = new FlatnessCheck(refP, new Point(160, 20), 2).ApproximateTerrainFlatness();

                        if (slope < (100 - (j * 5)))
                        {
                            bool skip = false;
                            {
                                for (int k = 0; k < BlacklistedBlocks.Count; k++)
                                {
                                    if (new TileCheck(new Rectangle(refP.X - 160, refP.Y - 20, 320, 40)).IsTileInside(BlacklistedBlocks[k]))
                                    {
                                        skip = true;
                                        break;
                                    }
                                }
                            }
                            if (!skip)
                            {
                                p = refP;
                                break;
                            }
                        }
                    }
                }
            }
            if (p == refP) break;
        }

        return p;
    }
}
