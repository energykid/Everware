using Everware.Content.Base.Items;
using Everware.Content.Meteor;
using Everware.Utils;
using Terraria.ID;

namespace Everware.Content;

public class TestItem : EverItem
{
    public static Vector2 ScreenLock = Vector2.Zero;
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
            Vector2 v = Main.MouseWorld;

            if (ScreenLock == Vector2.Zero) ScreenLock = v;
            else ScreenLock = Vector2.Zero;
        }
        return base.UseItem(player);
    }

    [ModSystemHooks.ModifyScreenPosition]
    public void LockScreen()
    {
        if (ScreenLock != Vector2.Zero)
            Main.screenPosition = Vector2.Lerp(ScreenLock, Main.LocalPlayer.Center - new Vector2(Main.screenWidth / 2, Main.screenHeight / 2), 0f);
    }
}
