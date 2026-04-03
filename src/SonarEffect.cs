using MonoMod.RuntimeDetour;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace Shocker
{
    public class SonarEffect
    {
        public class DetectableObj
        {
            public float lightUp;
            public Color HLColor
            {
                get
                {
                    if (detectTarget != null && detectTarget is GraphicsModule && (detectTarget as GraphicsModule).owner is Creature)
                    {
                        return ShadeColor1;
                    }
                    else
                    {
                        return ShadeColor2;
                    }
                }
            }
            public IDrawable detectTarget;
            public DetectableObj(IDrawable drawable)
            {
                detectTarget = drawable;
            }

        }

        public static Color ShadeColor1 = new Color(0.01f, 0, 0);
        public static Color ShadeColor2 = new Color(0, 0.01f, 0.01f);
        public static ConditionalWeakTable<IDrawable, DetectableObj> detectableObj = new ConditionalWeakTable<IDrawable, DetectableObj>();
        public static bool anyShockerPlayer;

        public void Hook()
        {
            On.PhysicalObject.Update += PhysicalObject_Update;
            On.RainWorldGame.ctor += RainWorldGame_ctor;
            On.RainWorldGame.Update += RainWorldGame_Update;
            On.UpdatableAndDeletable.ctor += UpdatableAndDeletable_ctor;
            On.UpdatableAndDeletable.Update += UpdatableAndDeletable_Update;
            On.GraphicsModule.ctor += GraphicsModule_ctor;
            On.GraphicsModule.Update += GraphicsModule_Update;
            On.RoomCamera.ApplyPalette += RoomCamera_ApplyPalette;
            On.RoomCamera.ChangeBothPalettes += RoomCamera_ChangeBothPalettes;
            On.RoomCamera.ChangeFadePalette += RoomCamera_ChangeFadePalette;
            On.RoomCamera.ChangeRoom += RoomCamera_ChangeRoom;
            On.RoomCamera.ApplyEffectColorsToPaletteTexture += RoomCamera_ApplyEffectColorsToPaletteTexture;
            On.RoomCamera.ApplyEffectColorsToAllPaletteTextures += RoomCamera_ApplyEffectColorsToAllPaletteTextures;
            On.Room.Update += Room_Update;
            On.RoomCamera.SpriteLeaser.Update += SpriteLeaser_Update;
            Hook lightSourceColorHook = new Hook(
                typeof(LightSource).GetProperty("color", propFlags).GetGetMethod(),
                typeof(SonarEffect).GetMethod("LightSource_color_get", methodFlags)
                );
            //ItemHook();
        }

        private void UpdatableAndDeletable_Update(On.UpdatableAndDeletable.orig_Update orig, UpdatableAndDeletable self, bool eu)
        {
            orig(self, eu);
            if (self is IDrawable && self is not ShockerSonar && !detectableObj.TryGetValue(self as IDrawable, out var module))
            {
                detectableObj.Add(self as IDrawable, new DetectableObj(self as IDrawable));
            }
        }

        private void GraphicsModule_Update(On.GraphicsModule.orig_Update orig, GraphicsModule self)
        {
            orig(self);
            if (!detectableObj.TryGetValue(self, out var module))
            {
                detectableObj.Add(self, new DetectableObj(self));
            }
        }

        private void RainWorldGame_ctor(On.RainWorldGame.orig_ctor orig, RainWorldGame self, ProcessManager manager)
        {
            anyShockerPlayer = false;
            orig(self, manager);
            if (self.IsStorySession && self.StoryCharacter == ShockerPlugin.Shocker)
            {
                anyShockerPlayer = true;
            }
        }

        private void PhysicalObject_Update(On.PhysicalObject.orig_Update orig, PhysicalObject self, bool eu)
        {
            orig(self, eu);
            if (self is IDrawable && !detectableObj.TryGetValue(self as IDrawable, out var module))
            {
                detectableObj.Add(self as IDrawable, new DetectableObj(self as IDrawable));
            }
        }

        private void RainWorldGame_Update(On.RainWorldGame.orig_Update orig, RainWorldGame self)
        {
            orig(self);
            bool flag = false;
            if (self.Players != null)
            {
                for (int i = 0; i < self.Players.Count; i++)
                {
                    if (self.Players[i].realizedCreature != null && (self.Players[i].realizedCreature as Player).slugcatStats.name == ShockerPlugin.Shocker)
                    {
                        flag = true;
                        break;
                    }
                }
            }
            anyShockerPlayer = flag;
        }

        private void SpriteLeaser_Update(On.RoomCamera.SpriteLeaser.orig_Update orig, RoomCamera.SpriteLeaser self, float timeStacker, RoomCamera rCam, Vector2 camPos)
        {
            orig(self, timeStacker, rCam, camPos);
            if (anyShockerPlayer && detectableObj.TryGetValue(self.drawableObject, out var drawable))
            {
                if (self.drawableObject is ShockerSonar)
                {
                    return;
                }

                if (self.drawableObject is PlayerGraphics)
                {
                    return;
                }

                if (self.drawableObject is VultureGraphics && (self.drawableObject as VultureGraphics).shadowMode)
                {
                    return;
                }

                for (int i = 0; i < self.sprites.Length; i++)
                {
                    self.sprites[i].color = drawable.HLColor;
                }
            }
        }

        private void GraphicsModule_ctor(On.GraphicsModule.orig_ctor orig, GraphicsModule self, PhysicalObject ow, bool internalContainers)
        {
            orig(self, ow, internalContainers);
            if (anyShockerPlayer && !detectableObj.TryGetValue(self, out var drawable))
            {
                detectableObj.Add(self, new DetectableObj(self));
            }
        }

        private void UpdatableAndDeletable_ctor(On.UpdatableAndDeletable.orig_ctor orig, UpdatableAndDeletable self)
        {
            orig(self);
            if (anyShockerPlayer && self is not ShockerSonar && self is IDrawable)
            {
                if (self is PhysicalObject || self is FlareBomb.Stalk)
                {
                    if (!detectableObj.TryGetValue((self as IDrawable), out var drawable))
                    {
                        detectableObj.Add(self as IDrawable, new DetectableObj(self as IDrawable));
                    }
                }
            }
        }

        private void RoomCamera_ApplyPalette(On.RoomCamera.orig_ApplyPalette orig, RoomCamera self)
        {
            if (anyShockerPlayer)
            {
                self.currentPalette = new RoomPalette(self.paletteTexture, 1f - self.paletteTexture.GetPixel(9, 7).r, 1f - self.paletteTexture.GetPixel(30, 7).r, self.paletteTexture.GetPixel(2, 7), self.paletteTexture.GetPixel(4, 7), self.paletteTexture.GetPixel(5, 7), self.paletteTexture.GetPixel(6, 7), self.paletteTexture.GetPixel(7, 7), self.paletteTexture.GetPixel(8, 7), self.paletteTexture.GetPixel(1, 7), self.paletteTexture.GetPixel(0, 7), self.paletteTexture.GetPixel(10, 7), self.paletteTexture.GetPixel(11, 7), self.paletteTexture.GetPixel(12, 7), self.paletteTexture.GetPixel(13, 7));
                Color pixel = self.paletteTexture.GetPixel(9, 7);
                float value = 1f - pixel.r;
                if (pixel.r == 0f && pixel.g == 0f && pixel.b > 0f)
                {
                    value = 1f + pixel.b;
                }
                Shader.SetGlobalFloat("_fogAmount", value);
                for (int i = 0; i < self.spriteLeasers.Count; i++)
                {
                    self.spriteLeasers[i].UpdatePalette(self, self.currentPalette);
                }
                if (self.room != null && self.ghostMode > 0f)
                {
                    self.SetUpFullScreenEffect("GrabShaders");
                    self.fullScreenEffect.shader = self.game.rainWorld.Shaders["LevelMelt2"];
                    self.fullScreenEffect.color = new Color(1f, 0f, 0f);
                    self.lightBloomAlpha = Mathf.Pow(self.ghostMode, 0.5f) * 0.8f;
                    self.lightBloomAlphaEffect = RoomSettings.RoomEffect.Type.None;
                    self.fullScreenEffect.alpha = self.lightBloomAlpha;
                    return;
                }
                return;
            }
            orig(self);
        }

        private void RoomCamera_ChangeBothPalettes(On.RoomCamera.orig_ChangeBothPalettes orig, RoomCamera self, int palA, int palB, float blend)
        {
            if (anyShockerPlayer)
            {
                palA = 10;
                palB = 10;
            }
            orig(self, palA, palB, blend);
        }

        private void RoomCamera_ChangeFadePalette(On.RoomCamera.orig_ChangeFadePalette orig, RoomCamera self, int palB, float blend)
        {
            if (anyShockerPlayer)
            {
                palB = 10;
            }
            orig(self, palB, blend);
        }

        private void RoomCamera_ChangeRoom(On.RoomCamera.orig_ChangeRoom orig, RoomCamera self, Room newRoom, int cameraPosition)
        {
            orig(self, newRoom, cameraPosition);
            if (anyShockerPlayer)
            {
                if (newRoom.roomSettings.fadePalette == null)
                {
                    self.paletteBlend = 0f;
                    self.ChangeMainPalette(10);
                }
                else
                {
                    self.ChangeBothPalettes(10, 10, 0f);
                }
                self.ApplyEffectColorsToAllPaletteTextures(21, 21);
            }
        }
        private void RoomCamera_ApplyEffectColorsToPaletteTexture(On.RoomCamera.orig_ApplyEffectColorsToPaletteTexture orig, RoomCamera self, ref Texture2D texture, int color1, int color2)
        {
            orig(self, ref texture, color1, color2);
            if (anyShockerPlayer)
            {
                if (color1 > -1)
                {
                    texture.SetPixels(30, 4, 2, 2, RoomCamera.allEffectColorsTexture.GetPixels(21 * 2, 0, 2, 2, 0), 0);
                    texture.SetPixels(30, 12, 2, 2, RoomCamera.allEffectColorsTexture.GetPixels(21 * 2, 2, 2, 2, 0), 0);
                }
                if (color2 > -1)
                {
                    texture.SetPixels(30, 2, 2, 2, RoomCamera.allEffectColorsTexture.GetPixels(21 * 2, 0, 2, 2, 0), 0);
                    texture.SetPixels(30, 10, 2, 2, RoomCamera.allEffectColorsTexture.GetPixels(21 * 2, 2, 2, 2, 0), 0);
                }
            }
        }

        private void RoomCamera_ApplyEffectColorsToAllPaletteTextures(On.RoomCamera.orig_ApplyEffectColorsToAllPaletteTextures orig, RoomCamera self, int color1, int color2)
        {
            if (anyShockerPlayer)
            {
                self.ApplyEffectColorsToPaletteTexture(ref self.fadeTexA, 21, 21);
                if (self.paletteB > -1)
                {
                    self.ApplyEffectColorsToPaletteTexture(ref self.fadeTexB, 21, 21);
                }
                self.ApplyFade();
            }
            else
            {
                orig(self, color1, color2);
            }
        }

        private void Room_Update(On.Room.orig_Update orig, Room self)
        {
            orig(self);
            if (anyShockerPlayer)
            {
                if (!self.roomSettings.effects.Any(i => i.type == RoomSettings.RoomEffect.Type.SunBlock))
                {
                    self.AddObject(new SunBlocker());
                    self.roomSettings.effects.Add(new RoomSettings.RoomEffect(RoomSettings.RoomEffect.Type.SunBlock, 1, false));
                }
                
                foreach (var sLeaser in self.game.cameras[0].spriteLeasers)
                {
                    if (sLeaser.drawableObject is ShockerSonar)
                    {
                        continue;
                    }

                    if (sLeaser.drawableObject is CustomDecal)
                    {
                        (sLeaser.drawableObject as CustomDecal).Destroy();
                    }

                    bool flag = sLeaser.drawableObject is GraphicsModule;
                    bool flag2 = flag && (sLeaser.drawableObject as GraphicsModule).owner != null;
                    if (!flag)
                    {
                        if (sLeaser.sprites != null && sLeaser.sprites.Length > 0)
                        {
                            bool flag3 = sLeaser.drawableObject is PhysicalObject || sLeaser.drawableObject is FlareBomb.Stalk;
                            for (int i = 0; i < sLeaser.sprites.Length; i++)
                            {
                                if (sLeaser.sprites[i] is TriangleMesh)
                                {
                                    if (!flag3)
                                    {
                                        for (int j = 0; j < (sLeaser.sprites[i] as TriangleMesh).vertices.Length; j++)
                                        {
                                            (sLeaser.sprites[i] as TriangleMesh).MoveVertice(j, Vector2.zero);
                                        }
                                    }
                                    else
                                    {
                                        if (detectableObj.TryGetValue(sLeaser.drawableObject, out var drawable))
                                        {
                                            if ((sLeaser.sprites[i] as TriangleMesh).customColor)
                                            {
                                                for (int j = 0; j < (sLeaser.sprites[i] as TriangleMesh).vertices.Length; j++)
                                                {
                                                    (sLeaser.sprites[i] as TriangleMesh).verticeColors[j] = drawable.HLColor;
                                                }
                                            }
                                            else
                                            {
                                                sLeaser.sprites[i].color = drawable.HLColor;
                                            }
                                        }

                                    }
                                }
                                else
                                {
                                    if (!flag3 || (sLeaser.sprites[i].shader.name.Contains("Light") || sLeaser.sprites[i].shader.name == "FlareBomb"))
                                    {
                                        sLeaser.sprites[i].alpha = 0f;
                                    }
                                    else
                                    {
                                        if (detectableObj.TryGetValue(sLeaser.drawableObject, out var drawable))
                                        {
                                            sLeaser.sprites[i].color = drawable.HLColor;
                                        }
                                    }
                                }
                            }
                        }
                    }
                    else if ((sLeaser.drawableObject as GraphicsModule).owner is not Player)
                    {
                        if (detectableObj.TryGetValue(sLeaser.drawableObject, out var drawable))
                        {
                            if (sLeaser.sprites != null && sLeaser.sprites.Length > 0)
                            {
                                for (int i = 0; i < sLeaser.sprites.Length; i++)
                                {
                                    if (sLeaser.sprites[i] is TriangleMesh)
                                    {
                                        if ((sLeaser.sprites[i] as TriangleMesh).customColor)
                                        {
                                            for (int j = 0; j < (sLeaser.sprites[i] as TriangleMesh).vertices.Length; j++)
                                            {
                                                (sLeaser.sprites[i] as TriangleMesh).verticeColors[j] = drawable.HLColor;
                                            }
                                        }
                                        else
                                        {
                                            sLeaser.sprites[i].color = drawable.HLColor;
                                        }
                                    }
                                    else
                                    {
                                        if (sLeaser.sprites[i].shader != null && (sLeaser.sprites[i].shader.name.Contains("Light") || sLeaser.sprites[i].shader.name == "FlareBomb"))
                                        {
                                            sLeaser.sprites[i].color = Color.black;
                                        }
                                        else
                                        {
                                            sLeaser.sprites[i].color = drawable.HLColor;
                                        }
                                    }

                                }
                            }
                        }

                    }
                }

            }
        }


        BindingFlags propFlags = BindingFlags.Public | BindingFlags.Instance;
        BindingFlags methodFlags = BindingFlags.Public | BindingFlags.Static;

        public delegate Color orig_color(LightSource self);
        public static Color LightSource_color_get(orig_color orig, LightSource self)
        {
            if(anyShockerPlayer)
                return Color.black;
            return orig(self);
        }
    }
}
