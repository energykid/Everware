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
        AddMapEntry(new Color(55, 71, 168));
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
        spriteBatch.Draw(asset.Value, position, asset.Frame(), Color.White, rotation, Vector2.Zero, scale, SpriteEffects.None, 0f);
    }
}
