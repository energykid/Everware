using Everware.Content.Base;
using Everware.Content.Base.Items;
using Everware.Content.Base.Tiles;
using Everware.Utils;
using Terraria.ID;

namespace Everware.Content.Meteor.Tiles;

public class MagicStoneTile : EverTile
{
    public override bool UsesExtraTarget => true;
    public override string Texture => "Everware/Assets/Textures/Meteor/Tiles/MagicStoneTile";
    public override void SetStaticDefaults()
    {
        base.SetStaticDefaults();
        DustType = DustID.Asphalt;
        HitSound = SoundID.Tink;
        Main.tileMerge[ModContent.TileType<CharredSoilTile>()][Type] = true;
        Main.tileLighted[Type] = true;
        AddMapEntry(new Color(55, 71, 168));
    }

    public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b)
    {
        int k = 0;

        for (int l = 0; l < 4; l++)
        {
            Point p = new Point(i, j) + new Vector2(1, 0).RotatedBy(l * MathHelper.PiOver2).ToPoint();
            Tile t = Main.tile[p];

            if (t.HasTile && Main.tileSolid[t.TileType])
            {
                k++;
            }
        }

        if (k < 4)
        {
            float s1 = (float)Math.Sin((GlobalTimer.Value / 30) + (i / 4f) + (j / 6f));
            float s2 = (float)Math.Sin((GlobalTimer.Value / 30) + (i / 3f) + (j / 5f) + MathHelper.Pi);
            float s = Math.Max(s1, s2) + 0.4f;
            r = 0.3f * s;
            g = 0f;
            b = 1f * s;
        }
        base.ModifyLight(i, j, ref r, ref g, ref b);
    }

    public override void ExtraDrawSingleTile(int i, int j)
    {
        var asset = Assets.Textures.Meteor.Tiles.MagicStoneGlow.Asset;

        int paint = Main.tile[i, j].TileColor;

        Texture2D? texture = null;

        bool useColor = paint > PaintID.None && !TryGetPaintTexture(paint, asset, out texture);

        texture ??= asset.Value;

        DrawingUtils.DrawSlopedTile(Main.spriteBatch, texture, i, j, Color.White, new Vector2(8f, 8f) - ScreenOffset);
    }
    public override void ExtraDrawEverything()
    {
        var effect = Assets.Effects.Meteor.MagicStoneStreaks.CreateGlow();

        effect.Parameters.NoiseTexture = Assets.Textures.Misc.PerlinNoise.Asset.Value;
        effect.Parameters.ScreenPosition = new Vector2(Main.screenPosition.X / ExtraTarget.Target.Width, Main.screenPosition.Y / ExtraTarget.Target.Height * Main.LocalPlayer.gravDir);
        effect.Parameters.Progress = Main.LocalPlayer.gravDir == 1 ? GlobalTimer.Value / 10 : GlobalTimer.Value / -10;
        effect.Parameters.NoiseScale = new Vector2(20f, 1f) * 0.6f;
        effect.Parameters.Resolution = ExtraTarget.Target.Size() / 2f;
        effect.Parameters.Resolution2 = Assets.Textures.Misc.PerlinNoise.Asset.Size() / 2f;

        effect.Apply();

        Main.spriteBatch.End(out var sb);
        Main.spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, Main.DefaultSamplerState, null, Main.Rasterizer, effect.Shader, Main.GameViewMatrix.TransformationMatrix);

        base.ExtraDrawEverything();

        Main.spriteBatch.Restart(sb);
    }
}
public class MagicStoneItem : EverPlaceableItem
{
    public override string Texture => "Everware/Assets/Textures/Meteor/Tiles/MagicStoneItem";
    public override int PlacementID => ModContent.TileType<MagicStoneTile>();

    public override void PostDrawInInventory(SpriteBatch spriteBatch, Vector2 position, Rectangle frame, Color drawColor, Color itemColor,
        Vector2 origin, float scale)
    {
        var asset = Assets.Textures.Meteor.Tiles.MagicStoneItem_Glow.Asset;
        spriteBatch.Draw(asset.Value, position, asset.Frame(), Color.White, 0f, origin, scale, SpriteEffects.None, 0f);
    }

    public override void PostDrawInWorld(WorldItem item, SpriteBatch spriteBatch, Color lightColor, Color alphaColor, float rotation,
        float scale, int whoAmI)
    {
        var asset = Assets.Textures.Meteor.Tiles.MagicStoneItem_Glow.Asset;
        Rectangle frame = asset.Frame();
        Vector2 origin = frame.Size() / 2f;
        Vector2 vector2 = new Vector2((item.width / 2f) - origin.X, (item.height - frame.Height));
        Vector2 position = item.position - Main.screenPosition + origin + vector2;
        spriteBatch.Draw(asset.Value, position, asset.Frame(), Color.White, rotation, origin, scale, SpriteEffects.None, 0f);
    }
}
