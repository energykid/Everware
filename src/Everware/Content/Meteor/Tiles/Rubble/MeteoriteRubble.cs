using Everware.Content.Base.Items;
using Everware.Content.Base.Tiles;

namespace Everware.Content.Meteor.Tiles.Rubble;

public class MeteoriteRubbleTile3x2 : EverRubbleTile
{
    public override Color MapColor => new Color(116, 55, 55);
    public override int Frames => 5;
    public override int Width => 3;
    public override int Height => 2;
    public override string Texture => "Everware/Assets/Textures/Meteor/Tiles/MeteoriteRubble3x2";
}
public class MeteoriteRubbleTile1x2 : EverRubbleTile
{
    public override Color MapColor => new Color(116, 55, 55);
    public override int Frames => 2;
    public override int Width => 1;
    public override int Height => 2;
    public override string Texture => "Everware/Assets/Textures/Meteor/Tiles/MeteoriteRubble1x2";
}