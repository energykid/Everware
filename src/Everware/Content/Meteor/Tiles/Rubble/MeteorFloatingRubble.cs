using Everware.Content.Base.Items;
using Everware.Content.Base.Tiles;

namespace Everware.Content.Meteor.Tiles.Rubble;

public class MeteorFloatingRubble : EverFloatingRubbleTile
{
    public override int Frames => 9;
    public override int Width => 2;
    public override int Height => 2;
    public override string Texture => "Everware/Assets/Textures/Meteor/Tiles/MeteorFloatingRubble";
    public override string GlowmaskTexture => "Everware/Assets/Textures/Meteor/Tiles/MeteorFloatingRubble_Glow";
}
public class MeteorFloatingRubbleItem : EverPlaceableItem
{
    public override string Texture => "Everware/Assets/Textures/Meteor/Tiles/MagicStoneItem";
    public override int PlacementID => ModContent.TileType<MeteorFloatingRubble>();
}