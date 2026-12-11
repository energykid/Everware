using Everware.Content.Base.Items;
using Everware.Content.Base.Tiles;

namespace Everware.Content.Meteor.Tiles.Rubble;

public class CharredStoneRubbleTile2x2 : EverRubbleTile
{
    public override Color MapColor => new Color(18, 18, 18);
    public override int Frames => 2;
    public override int Width => 2;
    public override int Height => 2;
    public override string Texture => "Everware/Assets/Textures/Meteor/Tiles/CharredStoneRubble2x2";
}
public class CharredStoneRubbleTile1x2 : EverRubbleTile
{
    public override Color MapColor => new Color(18, 18, 18);
    public override int Frames => 2;
    public override int Width => 1;
    public override int Height => 2;
    public override string Texture => "Everware/Assets/Textures/Meteor/Tiles/CharredStoneRubble1x2";
}