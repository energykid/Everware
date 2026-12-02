using Everware.Content.Base;
using Everware.Content.Base.Tiles;
using Everware.Content.Quarry.Visual;
using Everware.Utils;
using Terraria.GameContent.Drawing;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ObjectData;

namespace Everware.Content.Quarry.Tiles;

public class WeldingStation : EverMultitile
{
    public override string Texture => "Everware/Assets/Textures/Quarry/WeldingStation";
    public override void SetStaticDefaults()
    {
        Main.tileSolid[Type] = false;
        Main.tileFrameImportant[Type] = true;
        
        TileID.Sets.HasOutlines[Type] = true;

        TileObjectData.newTile.CopyFrom(TileObjectData.Style6x3);

        TileObjectData.newTile.DrawYOffset = 6;

        TileObjectData.addTile(Type);
        
        AnimationFrameHeight = 3 * 18;

        AddMapEntry(new Color(101, 101, 101), Language.GetText("Mods.Everware.Items.WeldingStationItem.DisplayName"));
    }

    public override void MouseOver(int i, int j)
    {
        Player player = Main.LocalPlayer;

        player.noThrow = 2;
        player.cursorItemIconEnabled = true;
        player.cursorItemIconID = ModContent.ItemType<WeldingStationItem>();
    }

    public override void AnimateTile(ref int frame, ref int frameCounter)
    {
        if (++frameCounter > 4)
        {
            if (++frame >= 3)
            {
                frame = 0;
            }
            frameCounter = 0;
        }
        base.AnimateTile(ref frame, ref frameCounter);
    }

    public override void DrawEffects(int i, int j, SpriteBatch spriteBatch, ref TileDrawInfo drawData)
    {
        if (drawData.tileFrameX == 0 && drawData.tileFrameY == 0)
        {
            Main.instance.TilesRenderer.AddSpecialPoint(i, j, TileDrawing.TileCounterType.CustomNonSolid);
        }
    }

    public static readonly Asset<Texture2D> LaserTexture1 = Assets.Textures.Quarry.WeldingStation_LaserGrid.Asset;
    public static readonly Asset<Texture2D> LaserTexture2 = Assets.Textures.Quarry.WeldingStation_LaserGrid2.Asset;
    public static readonly Asset<Texture2D> LaserTexture2Glow = Assets.Textures.Quarry.WeldingStation_LaserGrid2_Glow.Asset;

    public override void SpecialDraw(int i, int j, SpriteBatch spriteBatch)
    {
        float Timer = GlobalTimer.Value;
        Color LightColor = Lighting.GetColor(new Point(i, j));

        float X = Easing.InOutQuad(LaserGridTimer.LaserGridCurrentX);

        Vector2 LaserX1 = new Vector2(-10 + (X * 10), 0f);
        Vector2 LaserX2 = new Vector2(10 - (X * 10), 0f);

        Vector2 BaseVector = new Vector2(i * 16, j * 16) + new Vector2(68, 6);

        Vector2 SparkBaseVector = new Vector2(i * 16, j * 16) + new Vector2(20, 20);

        if (!Main.gamePaused)
        {
            if (Main.rand.NextBool(3))
                new WeldingSpark(SparkBaseVector + new Vector2(-16, 0) + new Vector2(Main.rand.NextFloat(-2, 2), Main.rand.NextFloat(-2, 2)), new Vector2(-1f, -2f).RotatedByRandom(1f)).Spawn();

            if (Main.rand.NextBool(3))
                new WeldingSpark(SparkBaseVector + new Vector2(16, 0) + new Vector2(Main.rand.NextFloat(-2, 2), Main.rand.NextFloat(-2, 2)), new Vector2(1f, -2f).RotatedByRandom(1f)).Spawn();
        }

        Vector2 X1 = BaseVector + LaserX1;

        Vector2 X2 = BaseVector + LaserX2;

        if (!LaserGridTimer.LaserGridOn)
        {
            spriteBatch.Draw(LaserTexture1.Value, X1 - Main.screenPosition, LightColor);
            spriteBatch.Draw(LaserTexture1.Value, X2 - Main.screenPosition, LightColor);
        }
        else
        {
            Lighting.AddLight(BaseVector, 0.6f, 0f, 0f);
            spriteBatch.Draw(LaserTexture2.Value, BaseVector + LaserX1 - Main.screenPosition, LightColor);
            spriteBatch.Draw(LaserTexture2.Value, BaseVector + LaserX2 - Main.screenPosition, LightColor);
            spriteBatch.Draw(LaserTexture2Glow.Value, BaseVector + LaserX1 - Main.screenPosition, Color.White);
            spriteBatch.Draw(LaserTexture2Glow.Value, BaseVector + LaserX2 - Main.screenPosition, Color.White);
        }
    }

    [ModSystemHooks.PostUpdateEverything]
    public static void Update() { LaserGridTimer.Update(); }
    
    class LaserGridTimer
    {
        public static float LaserGridT = 0f;
        public static float LaserGridCurrentX = 0f;
        public static float LaserGridLastX = 0f;
        public static float LaserGridNextX = 0f;
        public static bool LaserGridOn = false;
        public static void Update()
        {
            LaserGridT -= 1f;
            if (LaserGridT < 0)
            {
                LaserGridLastX = LaserGridNextX;
                LaserGridT = 60;
                if (LaserGridOn)
                {
                    LaserGridOn = false;
                    LaserGridNextX = 0;
                }
                else
                {
                    LaserGridOn = true;
                    LaserGridNextX = 0.65f;
                }
            }
            LaserGridCurrentX = MathHelper.Lerp(LaserGridNextX, LaserGridLastX, (LaserGridT / 60));
        }
    }
}