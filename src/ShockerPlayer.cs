using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using RWCustom;
using MoreSlugcats;

namespace Shocker
{
    public class ShockerPlayer
    {
        public static void Hooks()
        {
            On.CentipedeAI.DoIWantToShockCreature += CentipedeAI_DoIWantToShockCreature;
            On.Centipede.Shock += Centipede_Shock;
            On.Weapon.HitSomething += Weapon_HitSomething;
        }

        private static bool CentipedeAI_DoIWantToShockCreature(On.CentipedeAI.orig_DoIWantToShockCreature orig, CentipedeAI self, AbstractCreature critter)
        {
            if (critter.realizedCreature != null && critter.realizedCreature is Player player && player.slugcatStats.name == ShockerPlugin.Shocker)
            {
                if (ShockerPlugin.module.TryGetValue(player, out var module))
                {
                    if (module.centiIgnoreCounter > 0)
                    {
                        return false;
                    }
                }
            }
            return orig(self, critter);
        }

        private static void Centipede_Shock(On.Centipede.orig_Shock orig, Centipede self, PhysicalObject shockObj)
        {
            if (shockObj is Player player && (shockObj as Player).slugcatStats.name == ShockerPlugin.Shocker)
            {
                bool flag1 = self.Red || self.AquaCenti;
                bool flag2 = !self.Small && self.size >= 0.33f;
                if (flag1 || flag2)
                {
                    int num = 400;
                    if (flag1)
                    {
                        num = 3600;
                    }
                    else if (flag2)
                    {
                        num = Mathf.RoundToInt(Mathf.Lerp(400, 3000, self.size));
                    }
                    player.Stun(num);

                    if (ShockerPlugin.module.TryGetValue(player, out var module))
                    {
                        module.centiIgnoreCounter = Mathf.RoundToInt(Mathf.Min(1.2f * num, num + 400));
                    }
                }

                self.room.PlaySound(SoundID.Centipede_Shock, self.mainBodyChunk);
                if (self.graphicsModule != null)
                {
                    (self.graphicsModule as CentipedeGraphics).lightFlash = 1f;
                    for (int i = 0; i < (int)Mathf.Lerp(4f, 8f, self.size); i++)
                    {
                        self.room.AddObject(new Spark(self.HeadChunk.pos, Custom.RNV() * Mathf.Lerp(4f, 14f, UnityEngine.Random.value), new Color(0.7f, 0.7f, 1f), null, 8, 14));
                    }
                }
                for (int j = 0; j < self.bodyChunks.Length; j++)
                {
                    self.bodyChunks[j].vel += Custom.RNV() * (6f * UnityEngine.Random.value);
                    self.bodyChunks[j].pos += Custom.RNV() * (6f * UnityEngine.Random.value);
                }
                for (int k = 0; k < shockObj.bodyChunks.Length; k++)
                {
                    shockObj.bodyChunks[k].vel += Custom.RNV() * (6f * UnityEngine.Random.value);
                    shockObj.bodyChunks[k].pos += Custom.RNV() * (6f * UnityEngine.Random.value);
                }
                if (self.AquaCenti)
                {
                    self.room.AddObject(new CreatureSpasmer(shockObj as Creature, false, (shockObj as Creature).stun));
                    (shockObj as Creature).LoseAllGrasps();
                }
                if (shockObj.Submersion > 0f)
                {
                    self.room.AddObject(new UnderwaterShock(self.room, self, self.HeadChunk.pos, 14, 80f, 1f, self, new Color(0.7f, 0.7f, 1f)));
                }
                return;
            }

            orig(self, shockObj);
        }
        private static bool Weapon_HitSomething(On.Weapon.orig_HitSomething orig, Weapon self, SharedPhysics.CollisionResult result, bool eu)
        {
            if (result.obj == null)
            {
                return false;
            }
            if (result.obj.abstractPhysicalObject.rippleLayer != self.abstractPhysicalObject.rippleLayer && !result.obj.abstractPhysicalObject.rippleBothSides && !self.abstractPhysicalObject.rippleBothSides)
            {
                return false;
            }
            if (result.obj != null && result.obj is Player player && (result.obj as Player).slugcatStats.name == ShockerPlugin.Shocker)
            {
                bool flag = (self.firstChunk.pos.x - player.firstChunk.pos.x) * player.flipDirection < 0;
                bool flag2 = (self.firstChunk.pos.x - player.bodyChunks[1].pos.x) * player.flipDirection < 0;
                if (flag || flag2)
                {
                    result.chunk.vel += self.firstChunk.vel * 0.15f;
                    if (flag)
                    {
                        player.Stun(10);
                    }

                    self.room.PlaySound(SoundID.Spear_Bounce_Off_Creauture_Shell, self.firstChunk);
                    self.vibrate = 20;
                    self.ChangeMode(Weapon.Mode.Free);
                    self.firstChunk.vel = self.firstChunk.vel * -0.5f + Custom.DegToVec(UnityEngine.Random.value * 360f) * (Mathf.Lerp(0.1f, 0.4f, UnityEngine.Random.value) * self.firstChunk.vel.magnitude);
                    self.SetRandomSpin();
                    return false;
                }
            }
            return orig(self, result, eu);
        }

    }
}

