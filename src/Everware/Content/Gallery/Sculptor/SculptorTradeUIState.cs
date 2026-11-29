using Everware.Common.Systems;
using Everware.Content.Base.ParticleSystem;
using Everware.Content.Reliquary;
using System.Collections.Generic;
using Terraria.GameContent.UI.Elements;
using Terraria.ID;
using Terraria.ModLoader.UI;
using Terraria.UI;
using Terraria.UI.Chat;

namespace Everware.Content.Gallery.Sculptor;

public class SculptorTradeUIState : UIState
{
    [GlobalItemHooks.ModifyTooltips]
    public static void AddTooltips()
    {

    }

    public static ParticleLayer Layer;
    public UIPanel BigPanel;
    public UITextBox DialogueText;
    public UIButton<string> ChiselButton;
    public SculptorStatueSlot StatueSlot;
    public SculptorStatueSlot MaterialSlot;
    Item[] Statue = { new Item(ItemID.None) };
    Item[] Material = { new Item(ItemID.None) };
    public Vector2 Position;
    public bool CanBeQuit = true;
    public int Timer = 0;

    public override void OnInitialize()
    {
        Layer = new ParticleLayer();

        BigPanel = new UIPanel();
        BigPanel.Width.Set(600, 0f);
        BigPanel.Height.Set(100, 0f);
        BigPanel.BackgroundColor = Color.CornflowerBlue.MultiplyRGBA(new(0.2f, 0.2f, 0.2f, 0.1f));
        BigPanel.BorderColor = Color.LightSkyBlue;

        DialogueText = new UITextBox("")
        {
            BackgroundColor = Color.Transparent,
            BorderColor = Color.Transparent
        };

        DialogueText.Left.Set(0, 0f);
        DialogueText.Top.Set(0, 0f);
        DialogueText.Width.Set(250, 0f);
        DialogueText.Height.Set(100, 0f);
        DialogueText.SetTextMaxLength(100);
        DialogueText.ShowInputTicker = false;

        List<string> key = ["One", "Two", "Three"];
        SetDialogue(Mods.Everware.NPCs.SculptorNPC.Dialogue.TradeGreeting.GetChildText(key[Main.rand.Next(key.Count)]).Value);

        ChiselButton = new UIButton<string>("Chisel!") { ClickSound = SoundID.MenuTick };
        ChiselButton.Left.Set(-65, 1f);
        ChiselButton.Width.Set(70, 0f);
        ChiselButton.Top.Set(-25, 1f);
        ChiselButton.Height.Set(30, 0f);
        ChiselButton.BackgroundColor = Color.CornflowerBlue.MultiplyRGBA(new(0.2f, 0.2f, 0.2f, 0.1f));
        ChiselButton.BorderColor = Color.LightSkyBlue;
        ChiselButton.OnLeftClick += Trade;

        StatueSlot = new SculptorStatueSlot();
        StatueSlot.Left.Set(0f, 0.04f);
        StatueSlot.Top.Set(0f, -0.25f);
        StatueSlot.HAlign = 1f;
        StatueSlot.VAlign = 1f;

        MaterialSlot = new SculptorStatueSlot();
        MaterialSlot.Left.Set(0f, 0.04f);
        MaterialSlot.Top.Set(0f, -0.25f);
        MaterialSlot.HAlign = 1f;
        MaterialSlot.VAlign = 1f;
        MaterialSlot.Scale = 0.75f;
        MaterialSlot.MaterialSlot = true;

        Append(BigPanel);
        BigPanel.Append(StatueSlot);
        BigPanel.Append(MaterialSlot);
        BigPanel.Append(ChiselButton);
        BigPanel.Append(DialogueText);
    }

    public void Trade(UIMouseEvent evt, UIElement listeningElement)
    {
        if (Timer < 0)
        {
            if (StatueSlot._itemArray[0] != null && MaterialSlot._itemArray[0] != null)
            {
                List<string> key = ["One", "Two", "Three"];
                SetDialogue(Mods.Everware.NPCs.SculptorNPC.Dialogue.NoStatue.GetChildText(key[Main.rand.Next(key.Count)]).Value);
                if (Statue[0].Name.Contains(" Statue"))
                    SetDialogue(Mods.Everware.NPCs.SculptorNPC.Dialogue.InvalidStatue.GetChildText(key[Main.rand.Next(key.Count)]).Value);
                /*if (Statue[0].type == ItemID.AngelStatue)
                    SetDialogue(Mods.Everware.NPCs.SculptorNPC.Dialogue.AngelStatue.GetChildText(key[Main.rand.Next(key.Count)]).Value);
                else*/
                {
                    foreach (Chiselable ch in ChiselablesList.AllChiselables)
                    {
                        // if statue is correct, but material is not
                        if (StatueSlot._itemArray[0].type == ch.BaseStatue
                                && MaterialSlot._itemArray[0].type != ch.UpgradeMaterial)
                        {
                            SetDialogue(Mods.Everware.NPCs.SculptorNPC.Dialogue.WrongMaterial.GetChildText(key[Main.rand.Next(key.Count)]).Value);
                        }

                        // if statue is correct, but there is no material
                        if (StatueSlot._itemArray[0].type == ch.BaseStatue
                                && MaterialSlot._itemArray[0].type == ItemID.None)
                        {
                            SetDialogue(Mods.Everware.NPCs.SculptorNPC.Dialogue.NoMaterial.GetChildText(key[Main.rand.Next(key.Count)]).Value);
                        }

                        // if statue is correct, but there is not enough of the correct material
                        if (StatueSlot._itemArray[0].type == ch.BaseStatue
                                && MaterialSlot._itemArray[0].type == ch.UpgradeMaterial
                                && MaterialSlot._itemArray[0].stack < ch.UpgradeStack)
                        {
                            SetDialogue(Mods.Everware.NPCs.SculptorNPC.Dialogue.NotEnoughMaterial.GetChildText(key[Main.rand.Next(key.Count)]).Value);
                        }

                        // if you gave the sculptor more than one statue
                        if (StatueSlot._itemArray[0].stack > 1)
                        {
                            SetDialogue(Mods.Everware.NPCs.SculptorNPC.Dialogue.TooManyStatues.GetChildText(key[Main.rand.Next(key.Count)]).Value);
                        }

                        // if everything is correct and the sculpt is ready
                        if (StatueSlot._itemArray[0].type == ch.BaseStatue
                            && MaterialSlot._itemArray[0].type == ch.UpgradeMaterial
                            && MaterialSlot._itemArray[0].stack >= ch.UpgradeStack
                            && StatueSlot._itemArray[0].stack == 1)
                        {
                            MaterialSlot._itemArray[0].stack -= ch.UpgradeStack;
                            if (MaterialSlot._itemArray[0].stack <= 0) MaterialSlot._itemArray[0] = new Item(ItemID.None);
                            StatueSlot.StartChiseling(ch.UpgradedStatue);
                            SetDialogue(Mods.Everware.NPCs.SculptorNPC.Dialogue.SculptAnimation.GetChildText(key[Main.rand.Next(key.Count)]).Value);
                            Timer = 60;
                        }
                    }
                }
            }
        }
    }

    public override void OnDeactivate()
    {
        base.OnDeactivate();

        if (StatueSlot._itemArray[0] != null && StatueSlot._itemArray[0].type != ItemID.None)
        {
            Main.LocalPlayer.QuickSpawnItem(new EntitySource_Parent(Main.LocalPlayer, "Item Drop"), StatueSlot._itemArray[0], StatueSlot._itemArray[0].stack);
            StatueSlot._itemArray[0] = new Item(ItemID.None);
        }
        if (MaterialSlot._itemArray[0] != null && MaterialSlot._itemArray[0].type != ItemID.None)
        {
            Main.LocalPlayer.QuickSpawnItem(new EntitySource_Parent(Main.LocalPlayer, "Item Drop"), MaterialSlot._itemArray[0], MaterialSlot._itemArray[0].stack);
            MaterialSlot._itemArray[0] = new Item(ItemID.None);
        }

        Layer.AllParticles.Clear();
    }

    public void SpawnChiselParticle(float rot)
    {
        float a = (Timer - 30) / 30f;
        new SculptorStatueSlot.SculptorHammerChiselParticle(rot, rot > 0 ? false : true, -a).Spawn(Layer);
    }

    public void SetDialogue(string value)
    {
        DialogueText.Left.Set(-5, 0f);
        DialogueText.TextColor = Color.Transparent;
        DialogueText.SetText(value);
    }

    public override void Update(GameTime gameTime)
    {
        ChiselButton.BackgroundColor = Color.Transparent;
        ChiselButton.BorderColor = Color.CornflowerBlue.MultiplyRGBA(new(0.2f, 0.2f, 0.2f, 0.1f));

        if (ChiselButton.ContainsPoint(Main.MouseScreen))
        {
            ChiselButton.BackgroundColor = Color.CornflowerBlue.MultiplyRGBA(new(0.2f, 0.2f, 0.2f, 0.1f));
            ChiselButton.BorderColor = new Color(0f, 0f, 0f, 0.2f);
        }

        Layer.Update();

        ChiselButton.ClickSound = SoundID.MenuTick;

        Timer--;
        if (Timer == 20)
        {
            SoundEngine.PlaySound(Assets.Sounds.NPC.ChiselComplete.Asset);
            List<string> key = ["One", "Two", "Three"];
            SetDialogue(Mods.Everware.NPCs.SculptorNPC.Dialogue.SculptAnimationFinished.GetChildText(key[Main.rand.Next(key.Count)]).Value);

            StatueSlot.SetChiselPoints(0f);
            StatueSlot.SetItemFinal();
        }
        if (Timer > 30 && Timer % 8 == 0)
        {
            float vv = (Timer - 30) * 3;
            SpawnChiselParticle(MathHelper.ToRadians(Timer % 16 >= 8 ? vv : -vv));
            StatueSlot.SetChiselPoints(((float)Timer - 30) / 30);
        }

        StatueSlot.Left.Set(0f, 0.01f);
        StatueSlot.Top.Set(0f, -0.45f);
        StatueSlot.HAlign = 1f;
        StatueSlot.VAlign = 1f;

        MaterialSlot.Left.Set(0f, 0.01f);
        MaterialSlot.Top.Set(0f, -0.4f);
        MaterialSlot.HAlign = 0.92f;
        MaterialSlot.VAlign = 1f;

        float v = 200;
        if (Main.screenHeight > 1000) v = -50;

        BigPanel.Left.Set(Position.X - 300 - Main.screenPosition.X, 0f);
        BigPanel.Top.Set(Position.Y + v - Main.screenPosition.Y, 0f);

        DialogueText.Left.Set(MathHelper.Lerp(DialogueText.Left.Pixels, 0f, 0.2f), 0f);
        DialogueText.Width.Set(300, 0f);
        DialogueText.TextHAlign = 0f;
        DialogueText.TextColor = Color.Lerp(DialogueText.TextColor, Color.White, 0.45f);

        if (StatueSlot.IsMouseHovering)
        {
            StatueSlot.Scale = MathHelper.Lerp(StatueSlot.Scale, 1.1f, 0.4f);
        }
        else
        {
            StatueSlot.Scale = MathHelper.Lerp(StatueSlot.Scale, 1f, 0.4f);
        }

        if (MaterialSlot.IsMouseHovering)
        {
            MaterialSlot.Scale = MathHelper.Lerp(MaterialSlot.Scale, 0.9f, 0.4f);
        }
        else
        {
            MaterialSlot.Scale = MathHelper.Lerp(MaterialSlot.Scale, 0.75f, 0.4f);
        }
    }
}
public class SculptorStatueSlot : UIElement
{
    public float Scale = 1f;

    public bool MaterialSlot = false;

    public Item[] _itemArray = new Item[1] {
        new Item(ItemID.None)
    };

    public int _itemSlotContext;

    public class SculptorHammerChiselParticle : Particle
    {
        float Outset = 0f;
        float Pitch = 0f;
        Vector2 targetPos = Vector2.Zero;
        float Timer = 0f;
        bool Flip = false;
        float HammerRot = -45f;
        public SculptorHammerChiselParticle(float rotation, bool flip, float pitch) : base(Vector2.Zero, Vector2.Zero, Vector2.One, null, null)
        {
            Pitch = pitch;
            Flip = flip;
            Vector2 cen = ReliquaryUISystem.TradeState.StatueSlot.GetDimensions().Center();
            Outset = Main.rand.NextFloat(2f, 10f);
            Rotation = rotation;
            position = cen + new Vector2(Main.rand.NextFloat(-2, 2), Main.rand.NextFloat(-2, 2)) + new Vector2(0, -5).RotatedBy(Rotation);
            targetPos = position;
            position += new Vector2(0, -10).RotatedBy(targetPos.AngleFrom(cen));
            position.X += Flip ? -30 : 30;
            targetPos.X += Flip ? -10 : 10;
            Scale = new Vector2(0.2f, 0f);
        }
        public override void Update()
        {
            if (Timer < 15)
            {
                HammerRot = MathHelper.Lerp(HammerRot, -90f, 0.1f);
                if (Timer > 10)
                {
                    HammerRot = MathHelper.Lerp(HammerRot, -30f, 0.1f);
                }

                position = Vector2.Lerp(position, targetPos, 0.3f);
                Scale = Vector2.Lerp(Scale, Vector2.One, 0.4f);
            }
            if (Timer > 23) Opacity *= 0.6f;
            if (Timer == 15)
            {
                position = Vector2.Lerp(position, ReliquaryUISystem.TradeState.StatueSlot.GetDimensions().Center(), 0.1f);
                HammerRot = 0f;
                SoundEngine.PlaySound(SoundID.Tink.WithPitchOffset(-0.5f + Pitch).WithPitchVariance(0.2f));
            }
            if (Timer > 30)
            {
                Kill();
            }
            Timer++;
        }
        public override void Draw()
        {
            Vector2 p1 = position;
            Vector2 p2 = position + new Vector2(16 * (Flip ? -1 : 1), -30).RotatedBy(Rotation);

            float rot = Rotation;
            float k = -90f - HammerRot;
            float rot2 = Rotation + MathHelper.ToRadians(k * (Flip ? -1 : 1));

            Asset<Texture2D> Chisel = Assets.Textures.Gallery.Sculptor.SculptorUIChisel.Asset;
            Asset<Texture2D> Hammer = Assets.Textures.Gallery.Sculptor.SculptorUIHammer.Asset;

            Main.EntitySpriteDraw(Chisel.Value, p1 + new Vector2(0, 4), Chisel.Frame(), Color.Black.MultiplyRGBA(new(Opacity, Opacity, Opacity, Opacity * 0.2f)), rot, new Vector2(3, 24), Scale * 1.2f, SpriteEffects.None);
            Main.EntitySpriteDraw(Hammer.Value, p2 + new Vector2(0, 4), Hammer.Frame(), Color.Black.MultiplyRGBA(new(Opacity, Opacity, Opacity, Opacity * 0.2f)), rot2, new Vector2(10, 20), Scale * 1.2f, Flip ? SpriteEffects.FlipHorizontally : SpriteEffects.None);

            Main.EntitySpriteDraw(Chisel.Value, p1, Chisel.Frame(), Color.White.MultiplyRGBA(new(Opacity, Opacity, Opacity, Opacity)), rot, new Vector2(3, 24), Scale, SpriteEffects.None);
            Main.EntitySpriteDraw(Hammer.Value, p2, Hammer.Frame(), Color.White.MultiplyRGBA(new(Opacity, Opacity, Opacity, Opacity)), rot2, new Vector2(10, 20), Scale, Flip ? SpriteEffects.FlipHorizontally : SpriteEffects.None);
        }
    }

    public SculptorStatueSlot()
    {
        _itemSlotContext = 0;
        Width = new StyleDimension(48f, 0f);
        Height = new StyleDimension(48f, 0f);
    }

    public void HandleItemSlotLogic()
    {
        if (IsMouseHovering)
        {
            Main.LocalPlayer.mouseInterface = true;
            Item inv = _itemArray[0];
            ItemSlot.OverrideHover(ref inv, _itemSlotContext);

            if (!MaterialSlot)
            {
                bool leftClickDown = Main.mouseLeftRelease && Main.mouseLeft;

                if (leftClickDown)
                {
                    if (Main.mouseItem.type != ItemID.None)
                    {
                        if (inv.type == ItemID.None)
                        {
                            inv = new Item(Main.mouseItem.type, 1);
                            Main.mouseItem.stack--;

                            SoundEngine.PlaySound(7);
                        }
                        else
                        {
                            if (Main.mouseItem.type == inv.type)
                            {
                                Main.mouseItem.stack++;
                                inv = new Item(ItemID.None);

                                SoundEngine.PlaySound(7);
                            }
                            else
                            {
                                if (Main.mouseItem.stack == 1)
                                {
                                    Terraria.Utils.Swap(ref inv, ref Main.mouseItem);

                                    SoundEngine.PlaySound(7);
                                }
                            }
                        }
                    }
                    else
                    {
                        Terraria.Utils.Swap(ref inv, ref Main.mouseItem);

                        SoundEngine.PlaySound(7);
                    }
                }

                if (inv.type != 0)
                    ItemSlot.RightClick(ref inv, _itemSlotContext);
            }
            else
            {
                ItemSlot.LeftClick(ref inv, _itemSlotContext);
                ItemSlot.RightClick(ref inv, _itemSlotContext);
            }

            ItemSlot.MouseHover(ref inv, _itemSlotContext);
            _itemArray[0] = inv;
        }
    }

    public Item StatueToObtain = new Item(ItemID.AngelStatue);
    public Vector2[] ChiselPoints = { Vector2.Zero, Vector2.Zero, Vector2.Zero, Vector2.Zero };
    public bool DrawChiselAnim = false;

    public void SetChiselPoints(float progress)
    {
        DrawChiselAnim = true;
        ChiselPoints[0] = new Vector2(0f, progress + Main.rand.NextFloat(-0.1f, 0.1f));
        ChiselPoints[1] = new Vector2(Main.rand.NextFloat(0.2f, 0.4f), progress + Main.rand.NextFloat(-0.1f, 0.1f));
        ChiselPoints[2] = new Vector2(Main.rand.NextFloat(0.6f, 0.8f), progress + Main.rand.NextFloat(-0.1f, 0.1f));
        ChiselPoints[3] = new Vector2(1f, progress + Main.rand.NextFloat(-0.1f, 0.1f));
        Scale += 0.15f;
        SoundEngine.PlaySound(SoundID.Dig.WithPitchOffset(1f).WithVolumeScale(0.5f));
    }

    public void SetItemFinal()
    {
        DrawChiselAnim = false;
        _itemArray[0] = StatueToObtain;
    }

    public void StartChiseling(int statueToChiselTo)
    {
        SetChiselPoints(1f);
        DrawChiselAnim = true;
        StatueToObtain = new Item(statueToChiselTo);
    }

    protected override void DrawSelf(SpriteBatch spriteBatch)
    {
        var font = FontAssets.MouseText;

        HandleItemSlotLogic();

        if (Scale < 0.9f)
        {
            float sc = MathHelper.Lerp(Scale, 1f, 0.2f);

            Vector2 pos = GetDimensions().Center() + new Vector2(16, -15 - (sc * 10f));

            var asset = Assets.Textures.Gallery.Sculptor.SculptorUIArrow.Asset;

            spriteBatch.Draw(asset.Value, pos, asset.Frame(), Color.White, 0f, asset.Frame().Size() * new Vector2(0.8f, 0.5f), new Vector2(1f, MathHelper.Lerp(0.9f, sc, -1f)), SpriteEffects.None, 0f);
        }

        Item inv = _itemArray[0];
        Item inv2 = StatueToObtain;
        Vector2 position = GetDimensions().Center();
        Asset<Texture2D> tex = Assets.Textures.Gallery.Sculptor.SculptorStatueSlot.Asset;
        Main.EntitySpriteDraw(tex.Value, position, tex.Frame(), Color.White, 0f, tex.Frame().Size() / 2f, Scale, SpriteEffects.None);

        string str = "";
        if (MaterialSlot)
        {

            if (inv.type == ItemID.None)
            {
                Item it = ReliquaryUISystem.TradeState.StatueSlot._itemArray[0];
                if (it != null && it.type != ItemID.None)
                {
                    Chiselable? ch = ChiselablesList.AllChiselables.Find(a =>
                    {
                        return a.BaseStatue.Equals(it.type);
                    });

                    if (ch != null)
                    {
                        Main.instance.DrawItem_GetBasics(new Item(ch.UpgradeMaterial), 0, out Texture2D tx, out Rectangle fr, out Rectangle gmFr);
                        float sc2 = 1f - ((float)Math.Clamp((fr.Size().Length() / 2f) - 40, 0, 1) * 0.3f);

                        Main.EntitySpriteDraw(tx, position, fr, Color.White.MultiplyRGBA(new(0.5f, 0.5f, 0.5f, 0.5f)), 0f, fr.Size() / 2f, Scale * sc2, SpriteEffects.None);

                        str = ch.UpgradeStack.ToString();
                    }
                }
            }
            else
            {
                Item it = ReliquaryUISystem.TradeState.StatueSlot._itemArray[0];
                if (it != null && it.type != ItemID.None)
                {
                    Chiselable? ch = ChiselablesList.AllChiselables.Find(a =>
                    {
                        return a.BaseStatue.Equals(it.type);
                    });

                    if (ch != null)
                        str = "/" + ch.UpgradeStack.ToString();
                }
                str = inv.stack.ToString() + str;
            }
        }

        if (inv2 != null && inv != null && inv.type != ItemID.None)
        {
            var chiselTarget = ScreenspaceTargetProvider.Shared.Create(
                Main.instance.GraphicsDevice,
                (width, height) => (200, 200)
            );

            Main.instance.DrawItem_GetBasics(inv, 0, out Texture2D tx, out Rectangle fr, out Rectangle gmFr);

            float sc2 = 1f - ((float)Math.Clamp((fr.Size().Length() / 2f) - 40, 0, 1) * 0.3f);

            {
                Main.spriteBatch.End(out var sb);

                if (!DrawChiselAnim)
                {
                    Main.spriteBatch.Begin(sb);
                    Main.EntitySpriteDraw(tx, position, fr, Color.White, 0f, fr.Size() / 2f, Scale * sc2, SpriteEffects.None);

                    // draw text here idk
                }
                else
                {
                    using (chiselTarget.Scope(clearColor: Color.Transparent))
                    {
                        Main.spriteBatch.Begin(SpriteSortMode.Immediate, BlendState.AlphaBlend, Main.DefaultSamplerState, null, null);

                        Vector2 cen = new(100, 100);

                        Main.instance.DrawItem_GetBasics(inv2, 0, out Texture2D newItemTx, out Rectangle fr2, out Rectangle gmFr2);

                        sc2 = 1f - ((float)Math.Clamp((fr2.Size().Length() / 2f) - 40, 0, 1) * 0.3f);

                        List<Vector2> v2s1 = [];
                        List<Color> cols1 = [];
                        List<Vector2> tcs1 = [];

                        for (int i = 0; i < ChiselPoints.Length; i++)
                        {
                            Vector2 point = cen + ((ChiselPoints[i] - new Vector2(0.5f, 0.5f)) * (fr2.Size() / 2f) * sc2);
                            v2s1.Add(point);
                            v2s1.Add(point with { Y = cen.Y + (fr2.Height / 4f * sc2) });
                            cols1.Add(Color.White);
                            cols1.Add(Color.White);
                            tcs1.Add(ChiselPoints[i]);
                            tcs1.Add(ChiselPoints[i] with { Y = 1f });
                        }

                        PrimitiveDrawing.DrawPrimitiveStrip2(v2s1, cols1, new(200, 200), newItemTx, tcs1);

                        List<Vector2> v2s = [];
                        List<Color> cols = [];
                        List<Vector2> tcs = [];

                        for (int i = 0; i < ChiselPoints.Length; i++)
                        {
                            Vector2 point = cen + ((ChiselPoints[i] - new Vector2(0.5f, 0.5f)) * (fr.Size() / 2f) * sc2);
                            v2s.Add(point);
                            v2s.Add(point with { Y = cen.Y - (fr.Height / 4f * sc2) });
                            cols.Add(Color.White);
                            cols.Add(Color.White);
                            tcs.Add(ChiselPoints[i]);
                            tcs.Add(ChiselPoints[i] with { Y = 0f });
                        }

                        PrimitiveDrawing.DrawPrimitiveStrip2(v2s, cols, new(200, 200), tx, tcs);
                    }

                    Main.spriteBatch.End();
                    Main.spriteBatch.Begin(sb with { SamplerState = Main.DefaultSamplerState });

                    Main.EntitySpriteDraw(chiselTarget.Target, position, chiselTarget.Target.Bounds, Color.White, 0f, chiselTarget.Target.Bounds.Center(), Scale * 2f, SpriteEffects.None);
                }

                if (!DrawChiselAnim)
                {
                    Main.spriteBatch.End();
                    Main.spriteBatch.Begin(sb);
                }
            }
        }

        SculptorTradeUIState.Layer.Draw();

        Vector2 p = new Vector2(Scale * 5);
        if (str.Contains("/")) p.X -= 10;

        ChatManager.DrawColorCodedStringShadow(Main.spriteBatch, font.Value, str, position + p, new Color(0.1f, 0.1f, 0.2f, 0f), 0f, Vector2.Zero, Vector2.One);
        ChatManager.DrawColorCodedString(Main.spriteBatch, font.Value, str, position + p, Color.White, 0f, Vector2.Zero, Vector2.One);
    }
}
