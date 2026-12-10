using Everware.Content.Base.Items;
using Everware.Content.Base.Tiles;
using Everware.Content.Misc.Tiles;
using Terraria.ID;

namespace Everware.Content.Meteor.Tiles;

internal class CharredStone : EverPlaceableItem
{
    public override string Texture => "Everware/Assets/Textures/Meteor/Tiles/MagicStoneItem";
    public override int PlacementID => ModContent.TileType<CharredStoneTile>();
}

public class CharredStoneTile : EverTile
{
    public override string Texture => "Everware/Assets/Textures/Meteor/Tiles/MagicStoneTile";
    public override void SetStaticDefaults()
    {
        base.SetStaticDefaults();
        Main.tileMerge[ModContent.TileType<CharredSoilTile>()][Type] = true;
        Main.tileSolid[Type] = true;
        DustType = DustID.Asphalt;
        HitSound = SoundID.Tink;
        AddMapEntry(new Color(13, 13, 13));
    }
}

