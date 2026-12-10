using Everware.Content.Base.Items;
using Everware.Content.Base.Tiles;

namespace Everware.Content.Meteor.Tiles.Rubble;

public class MagicStoneRubbleTile2x2 : EverRubbleTile
{
    public override string GlowmaskTexture => "Everware/Assets/Textures/Meteor/Tiles/MagicStoneRubble2x2_Glow";
    public override int Frames => 2;
    public override int Width => 2;
    public override int Height => 2;
    public override string Texture => "Everware/Assets/Textures/Meteor/Tiles/MagicStoneRubble2x2";
}
public class MagicStoneRubble : EverPlaceableItem
{
    public override string Texture => "Everware/Assets/Textures/Meteor/Tiles/MagicStoneItem";
    public override int PlacementID => ModContent.TileType<MagicStoneRubbleTile2x2>();
}