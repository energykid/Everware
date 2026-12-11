using Everware.Content.Base.Items;
using Everware.Content.Base.Tiles;

namespace Everware.Content.Meteor.Tiles.Rubble;

public class MeteorFloatingRubble : EverFloatingRubbleTile
{
    public override Color MapColor => new Color(40, 40, 60);
    public override int Frames => 9;
    public override int Width => 2;
    public override int Height => 2;
    public override string Texture => "Everware/Assets/Textures/Meteor/Tiles/MeteorFloatingRubble";
    public override string GlowmaskTexture => "Everware/Assets/Textures/Meteor/Tiles/MeteorFloatingRubble_Glow";
}