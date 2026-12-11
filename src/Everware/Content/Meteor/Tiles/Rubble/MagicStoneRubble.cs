using Everware.Content.Base;
using Everware.Content.Base.Items;
using Everware.Content.Base.Tiles;

namespace Everware.Content.Meteor.Tiles.Rubble;

public class MagicStoneRubbleTile2x2 : EverRubbleTile
{
    public override Color MapColor => new Color(18, 68, 205);
    public override string GlowmaskTexture => "Everware/Assets/Textures/Meteor/Tiles/MagicStoneRubble2x2_Glow";
    public override int Frames => 2;
    public override int Width => 2;
    public override int Height => 2;
    public override string Texture => "Everware/Assets/Textures/Meteor/Tiles/MagicStoneRubble2x2";
    public override void SetStaticDefaults()
    {
        base.SetStaticDefaults();
        Main.tileLighted[Type] = true;
    }

    public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b)
    {
        float s1 = (float)Math.Sin((GlobalTimer.Value / 30) + (i / 4f) + (j / 6f));
        float s2 = (float)Math.Sin((GlobalTimer.Value / 30) + (i / 3f) + (j / 5f) + MathHelper.Pi);
        float s = Math.Max(s1, s2) + 0.4f;
        r = 0.3f * s;
        g = 0f;
        b = 1f * s;
        base.ModifyLight(i, j, ref r, ref g, ref b);
    }
}