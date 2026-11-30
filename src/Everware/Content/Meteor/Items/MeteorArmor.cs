using Everware.Config;
using Everware.Content.Base.Items;
using Terraria.ID;

namespace Everware.Content.Meteor.Items;

#region Armor Pieces
[AutoloadEquip(EquipType.Head)]
public class MeteorHelmet : EverEquipmentItem
{
    public override int VanillaID => ItemID.MeteorHelmet;
    public override bool ReplacementCondition => StyleSettings.MeteorSetEnabled;
    public override string Texture => "Everware/Assets/Textures/Meteor/Items/MeteorHelmet";
    public override int DuplicationAmount => 1;
    public override int Rarity => 5;

    public override void SetStaticDefaults()
    {
        base.SetStaticDefaults();
        AddArmorSet(Type,
            ModContent.ItemType<MeteorJacket>(),
            ModContent.ItemType<MeteorBoots>(),
            Mods.Everware.Items.MeteorHelmet.SetBonus.GetText());
    }

    public override void SetDefaults()
    {
        base.SetDefaults();
        Item.DefaultToArmor(4);
        Item.value = Sell.Gold(1) + Sell.Silver(25);
    }

    public override void UpdateArmorSet(Player player, ArmorSetBonus armorSetBonus)
    {
        base.UpdateArmorSet(player, armorSetBonus);
        player.GetModPlayer<MeteorCruiserPlayer>().MeteorSetBonus = true;
    }

    public override void Load()
    {
        On_Player.QuickMount += MountChanges;
    }

    private void MountChanges(On_Player.orig_QuickMount orig, Player self)
    {
        if (self.GetModPlayer<MeteorCruiserPlayer>().MeteorSetBonus)
        {
            if (!self.mount.Active && !self.controlDown)
                self.mount.SetMount(ModContent.MountType<Cruiser>(), self);
            else
                orig(self);
        }
        else
            orig(self);
    }
}
[AutoloadEquip(EquipType.Body)]
public class MeteorJacket : EverEquipmentItem
{
    public override int VanillaID => ItemID.MeteorSuit;
    public override bool ReplacementCondition => StyleSettings.MeteorSetEnabled;
    public override string Texture => "Everware/Assets/Textures/Meteor/Items/MeteorJacket";
    public override int DuplicationAmount => 1;
    public override int Rarity => 5;

    public override void SetDefaults()
    {
        base.SetDefaults();
        Item.DefaultToArmor(5);
        Item.value = Sell.Gold(1) + Sell.Silver(85);
    }
}
[AutoloadEquip(EquipType.Legs)]
public class MeteorBoots : EverEquipmentItem
{
    public override int VanillaID => ItemID.MeteorLeggings;
    public override bool ReplacementCondition => StyleSettings.MeteorSetEnabled;
    public override string Texture => "Everware/Assets/Textures/Meteor/Items/MeteorBoots";
    public override int DuplicationAmount => 1;
    public override int Rarity => 5;
    public override void SetDefaults()
    {
        base.SetDefaults();
        Item.DefaultToArmor(3);
        Item.value = Sell.Gold(1) + Sell.Silver(5);
    }
}
#endregion