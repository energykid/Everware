using Everware.Content.Base.Items;
using Everware.Content.Meteor;
using Everware.Utils;
using Terraria.ID;

namespace Everware.Content;

public class TestItem : EverItem
{
    public override string Texture => "Everware/Assets/Textures/Misc/TestItem";
    public override bool IsLoadingEnabled(Mod mod)
    {
        return true;
    }
    public override void SetDefaults()
    {
        base.SetDefaults();
        Item.useStyle = ItemUseStyleID.HoldUp;
        Item.useTime = Item.useAnimation = 20;
    }
    public override bool AltFunctionUse(Player player)
    {
        return false;
    }
    public override bool? UseItem(Player player)
    {
        if (player.ItemAnimationJustStarted)
        {
            Point p = Main.MouseWorld.ToTileCoordinates();
            MeteorGeneration.PlacePrism(p.X, p.Y, 4, Main.rand.NextBool() ? -1 : 1);
        }
        return base.UseItem(player);
    }
}
