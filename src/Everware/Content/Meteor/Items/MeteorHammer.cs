using Everware.Utils;
using System.Diagnostics;
using System.IO;
using Terraria.ID;

namespace Everware.Content.Meteor.Items;

internal class MeteorHammer : ModItem
{
    public override string Texture => "Everware/Assets/Textures/Meteor/Items/MeteorHammer";
    public override void SetDefaults()
    {
        Item.width = 18;
        Item.height = 18;
        Item.SetShopValues(ItemRarityID.White, Item.sellPrice(copper: 35));
        Item.noUseGraphic = true;
        Item.noMelee = true;
        Item.maxStack = Item.CommonMaxStack;

        Item.channel = true;
        Item.useTime = Item.useAnimation = 25;
        Item.UseSound = SoundID.Item1;
        Item.useStyle = ItemUseStyleID.Swing;
        Item.damage = 100;
        Item.DamageType = DamageClass.Melee;
        Item.knockBack = 4f;
        Item.shootSpeed = 5f;
        Item.shoot = ModContent.ProjectileType<MeteorHammerProjectile>();
    }

    public override bool CanUseItem(Player player) => player.heldProj == -1;
}

internal class MeteorHammerProjectile : ModProjectile
{
    private const float SWING_DISTANCE = 256f;

    public override string Texture => "Everware/Assets/Textures/Meteor/Items/MeteorHammer";

    private Vector3 _crossVector = Vector3.Zero;
    private Vector3 _oldPosition = Vector3.Zero;
    private bool _speedFlipped = false;


    private ref float Speed => ref Projectile.ai[1];

    private Vector3 Center3D
    {
        get => new Vector3(Projectile.Center, Projectile.ai[0]);
        set
        {
            Projectile.Center = new Vector2(value.X, value.Y);
            Projectile.ai[0] = value.Z;
        }
    }


    public override void SetDefaults()
    {
        Projectile.width = Projectile.height = 18;
        Projectile.friendly = true;
        Projectile.damage = 100;
        Projectile.knockBack = 4f;
        Projectile.DamageType = DamageClass.Melee;
        Projectile.timeLeft = 3600;
        Projectile.tileCollide = false;
        Projectile.penetrate = -1;
    }

    public override void SendExtraAI(BinaryWriter writer)
    {
        base.SendExtraAI(writer);
        writer.WriteVector3(_crossVector);
        writer.WriteVector3(_oldPosition);
        writer.Write(_speedFlipped);
    }
    public override void ReceiveExtraAI(BinaryReader reader)
    {
        base.ReceiveExtraAI(reader);
        _crossVector = reader.ReadVector3();
        _oldPosition = reader.ReadVector3();
        _speedFlipped = reader.ReadBoolean();
    }

    public override void OnSpawn(IEntitySource source)
    {
        _oldPosition = new Vector3(Projectile.Center, 0);
        Projectile.Center += Projectile.velocity;
        Speed = 3f;
    }

    public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
    {
        var velocity = Center3D - _oldPosition;

        _oldPosition = Center3D + velocity * (1f - target.knockBackResist);
        _speedFlipped = !_speedFlipped;
        Speed = 7f;
    }

    public override void AI()
    {
        Projectile.velocity = Vector2.Zero;
        Projectile.netUpdate = true;

        if (!Projectile.TryGetOwner(out Player? player))
        {
            Projectile.Kill();
            return;
        }

        Debug.Assert(player is not null);

        if (player.whoAmI != Main.myPlayer)
            return;

        int dir = Projectile.Center.X > player.Center.X ? 1 : -1;

        player.ChangeDir(dir);

        if (Center3D.Z > 0)
            player.heldProj = Projectile.whoAmI;
        else
            player.heldProj = -1;

        var player3D = new Vector3(player.Center, 0f);

        Vector2 mouse = (Main.MouseWorld - player.Center).SafeNormalize(Vector2.Zero);
        
        if (_speedFlipped)
            mouse = new Vector2(-mouse.Y, mouse.X);
        else
            mouse = new Vector2(mouse.Y, -mouse.X);

        _crossVector = _crossVector.Nlerp(new Vector3(mouse, 0.1f).SafeNormalize(Vector3.Zero), 0.75f);

        var oldPosition = Center3D;
        var velocity = Center3D - _oldPosition;

        Speed = MathHelper.Lerp(Speed, 3f, 0.95f);
        velocity += (Center3D - player3D).SafeNormalize(Vector3.Zero).Cross(_crossVector) * Speed;

        Center3D += velocity;
        _oldPosition = oldPosition;

        var vectorFrom = Center3D - player3D;
        float distance = Vector3.Distance(Center3D, player3D);
        float signedDistance = 0;

        if (distance > 0)
            signedDistance = (SWING_DISTANCE / distance) - 1f;

        Vector3 translation = vectorFrom * (signedDistance * 0.5f);

        Center3D += translation;


        // Give the illusion of the hammer moving in 3D space
        var velocity2D = velocity.XY();

        Projectile.scale = 1f / MathHelper.Clamp((1 - Center3D.Z / (SWING_DISTANCE * 3f)), 0.01f, 50);
        Projectile.rotation = Vector2.Zero.AngleFrom(velocity2D);
        Projectile.velocity = velocity2D * 0.01f;

        if (player.channel)
        {
            player.itemTime = player.itemAnimation = 25;
            return;
        }

        Projectile.Kill();
    }
}