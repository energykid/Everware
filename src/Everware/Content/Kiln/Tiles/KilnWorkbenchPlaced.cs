using Everware.Content.Base.Tiles;
using Everware.Content.Kiln.Visual;
using Terraria.ID;

namespace Everware.Content.Kiln.Tiles;

public class KilnWorkbenchPlaced : WorkbenchTemplate
{
    public override string Texture => "Everware/Assets/Textures/Kiln/KilnWorkbenchPlaced";
    public override void SetStaticDefaults()
    {
        base.SetStaticDefaults();
        DustType = ModContent.DustType<KilnPowderDust>();
        TileID.Sets.HasOutlines[Type] = true;
        SoundStyle style = new SoundStyle("Everware/Assets/Sounds/Tile/KilnstoneHit");
        AddMapEntry(new Color(181, 62, 59));
        style.PitchRange = (0f, 0.2f);
        HitSound = style;
    }

    public override void MouseOver(int i, int j)
    {
        Player player = Main.LocalPlayer;

        player.noThrow = 2;
        player.cursorItemIconEnabled = true;
        player.cursorItemIconID = ModContent.ItemType<KilnWorkbench>();
    }
}
