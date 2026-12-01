using Everware.Content.Base.Tiles;
using Everware.Content.Kiln.Visual;

namespace Everware.Content.Kiln.Tiles;

public class KilnBrickPlaced : EverTile
{
    public override string Texture => "Everware/Assets/Textures/Kiln/KilnBrickPlaced";
    public override void SetStaticDefaults()
    {
        base.SetStaticDefaults();
        DustType = ModContent.DustType<KilnPowderDust>();
        SoundStyle style = Assets.Sounds.Tile.KilnstoneHit.Asset;
        style.PitchRange = (-0.3f, -0.1f);
        HitSound = style;
        AddMapEntry(new Color(181, 62, 59));
    }
}