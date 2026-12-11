using System.IO;
using Terraria.ID;

namespace Everware.Core.Projectiles;

public abstract class EverHoldoutProjectile : EverProjectile
{
    public Vector2 MousePosition = Vector2.Zero;
    public int AmmoType = AmmoID.None;
    public Vector2 Offset = Vector2.Zero;
    public float RotationOffset = 0f;
    public float Rotation = 0f;
    public float FrontArmRotationOffset = 0f;
    public float BackArmRotationOffset = 0f;
    public float FrontArmExtension = 0f;
    public float BackArmExtension = 0f;
    public bool TwoHanded = false;
    public bool FrontHanded = true;
    public Rectangle Frame = Rectangle.Empty;
    public Vector2 Origin = Vector2.Zero;
    public Vector2 Scale = Vector2.One;
    public SpriteEffects Effects = SpriteEffects.None;
    public bool Persist = false;
    public bool AutoDirection = true;
    public int HitFrames = 0;
    public bool HasMouseBeenReleased = false;
    public bool Started = false;
    public bool AnimActive = true;
    public float Timer = 0f;
    public virtual bool SinglePersistent => false;
    public virtual Asset<Texture2D> Asset { get => ModContent.Request<Texture2D>(Texture); }
    public override void SetDefaults()
    {
        base.SetDefaults();
        Projectile.netImportant = true;
        Projectile.penetrate = -1;
        Projectile.friendly = true;
        Projectile.tileCollide = false;
        Projectile.usesLocalNPCImmunity = true;
        Projectile.localNPCHitCooldown = 2;
        Projectile.timeLeft = 9999;
    }
    public override void PostAI()
    {
        base.PostAI();
    }
    public override void SendExtraAI(BinaryWriter writer)
    {
        writer.Write(Rotation);
        writer.Write(RotationOffset);
        writer.Write(Persist);
        writer.Write(HitFrames);
        writer.Write(HasMouseBeenReleased);
        writer.Write(Started);
        writer.Write(Timer);
    }
    public override void ReceiveExtraAI(BinaryReader reader)
    {
        Rotation = reader.ReadSingle();
        RotationOffset = reader.ReadSingle();
        Persist = reader.ReadBoolean();
        HitFrames = reader.ReadInt32();
        HasMouseBeenReleased = reader.ReadBoolean();
        Started = reader.ReadBoolean();
        Timer = reader.ReadSingle();
    }
    public override void NetOnSpawn()
    {
        if (Asset != null)
            Frame = Asset.Frame();
    }
    public override bool? CanDamage()
    {
        return (base.CanDamage() == true || base.CanDamage() == null) && HitFrames > 0;
    }

    public override bool PreAI()
    {
        return true;
    }

    public void DeleteIfAnimationOver()
    {
        if (ShouldKill())
        {
            Projectile.Kill();
        }
    }
    public void SetPositionAndRotation()
    {
        Projectile.Center = Owner.MountedCenter + Offset + new Vector2(Owner.MountXOffset, 0);
        Projectile.rotation = Rotation + RotationOffset;
    }
    public void SetCompositeArms()
    {
        Owner.SetCompositeArmBack(false, Player.CompositeArmStretchAmount.None, 0f);
        Owner.SetCompositeArmFront(false, Player.CompositeArmStretchAmount.None, 0f);

        if (TwoHanded || !FrontHanded)
            Owner.SetCompositeArmBack(true, StretchAmountFromExtension(BackArmExtension), Rotation + BackArmRotationOffset - MathHelper.ToRadians(90f));
        if (TwoHanded || FrontHanded)
            Owner.SetCompositeArmFront(true, StretchAmountFromExtension(FrontArmExtension), Rotation + FrontArmRotationOffset - MathHelper.ToRadians(90f));
    }

    public override void AI()
    {
        Projectile.drawLayer = ProjectileDrawLayerID.HeldProj;
        
        Projectile.timeLeft = 10;

        if (!NetworkOwner.MouseDown && Started == false) HasMouseBeenReleased = true;


        if (AnimActive)
        {
            Projectile.ai[0] = Owner.itemTime;
        }
        else
        {
            Projectile.ai[0]--;
            DeleteIfAnimationOver();
        }

        if (Main.LocalPlayer.whoAmI == Projectile.owner)
        {
            MousePosition = Main.MouseWorld;

            if (AnimActive != Owner.ItemAnimationActive)
                Projectile.netUpdate = true;
            AnimActive = Owner.ItemAnimationActive;

            if (!Owner.HeldItem.autoReuse && Owner.itemAnimation <= 1)
            {
                AnimActive = false;
            }
        }

        HitFrames--;

        Owner.heldProj = Projectile.whoAmI;

        if (AutoDirection)
            Owner.direction = NetworkOwner.MousePosition.X < Owner.Center.X ? -1 : 1;

        SetCompositeArms();
        SetPositionAndRotation();

        if (!Started)
        {
            Projectile.netUpdate = true;
        }
        Started = true;
    }
    public override bool PreDraw(Player player, ref Color lightColor)
    {
        if (Asset != null)
            Main.EntitySpriteDraw(Asset.Value, Owner.MountedCenter + Offset + new Vector2(0, Owner.gfxOffY) - Main.screenPosition, Frame, lightColor, Projectile.rotation, Origin, Scale, Effects);

        return false;
    }
    public virtual Item? UseAmmo(Item item, Player owner)
    {
        if (AmmoType != AmmoID.None)
        {
            if (owner.HasAmmo(item))
            {
                owner.PickAmmo(item, out int projToShoot, out float speed, out int damage, out float knockBack, out int usedAmmoItemId);
                return new Item(usedAmmoItemId);
            }
        }
        return null;
    }
    public virtual bool ShouldKill()
    {
        if (Persist) return false;

        if (SinglePersistent) return !Owner.ItemAnimationActive;
        if (!Owner.HeldItem.autoReuse) return Owner.itemAnimation <= 1;
        return Projectile.ai[0] < -2 && !Persist;
    }
    public static Player.CompositeArmStretchAmount StretchAmountFromExtension(float ext)
    {
        switch (ext)
        {
            case > 0.75f:
                return Player.CompositeArmStretchAmount.Full;
            case > 0.5f:
                return Player.CompositeArmStretchAmount.ThreeQuarters;
            case > 0.25f:
                return Player.CompositeArmStretchAmount.Quarter;
            default:
                return Player.CompositeArmStretchAmount.None;
        }
    }
    public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
    {
        modifiers.HitDirectionOverride = Math.Sign(target.Center.X - Owner.Center.X);
        base.ModifyHitNPC(target, ref modifiers);
    }
}
