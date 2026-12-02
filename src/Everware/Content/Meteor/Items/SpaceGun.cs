using Everware.Common.Colors;
using Everware.Config;
using Everware.Content.Base.Items;
using Terraria.ID;

namespace Everware.Content.Meteor.Items;

public class SpaceGun : EverWeaponItem
{
    public override int VanillaID => ItemID.SpaceGun;
    public override bool ReplacementCondition => StyleSettings.MeteorSetEnabled;
    public override string Texture => "Everware/Assets/Textures/Meteor/Items/SpaceGun";
}