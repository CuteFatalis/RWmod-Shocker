using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace Shocker
{
    public class ShockerPlayerGraphic
    {

        private static ConditionalWeakTable<PlayerGraphics, ShockerPlayerGraphicsModule> modules;
        public static Dictionary<int, string> bodyPartName = new Dictionary<int, string>
            {
                {
                    0,
                    "Body"
                },
                {
                    1,
                    "Hips"
                },
                {
                    2,
                    "Tail"
                },
                {
                    3,
                    "Head"
                },
                {
                    4,
                    "Legs"
                },
                {
                    5,
                    "PlayerArm"
                },
                {
                    6,
                    "PlayerArm"
                },
                {
                    7,
                    "OnTop"
                },
                {
                    8,
                    "OnTop"
                },
                {
                    9,
                    "Face"
                }
            };

        public ShockerPlayerGraphic() { }

        public void Hook()
        {
            modules = new ConditionalWeakTable<PlayerGraphics, ShockerPlayerGraphicsModule>();
            On.PlayerGraphics.ctor += PlayerGraphics_ctor;
            On.PlayerGraphics.InitiateSprites += PlayerGraphics_InitiateSprites;
            On.PlayerGraphics.DrawSprites += PlayerGraphics_DrawSprites;
            On.PlayerGraphics.AddToContainer += PlayerGraphics_AddToContainer;
            On.PlayerGraphics.ApplyPalette += PlayerGraphics_ApplyPalette;
            On.PlayerGraphics.Reset += PlayerGraphics_Reset;
            On.PlayerGraphics.Update += PlayerGraphics_Update;

        }

        private void PlayerGraphics_ApplyPalette(On.PlayerGraphics.orig_ApplyPalette orig, PlayerGraphics self, RoomCamera.SpriteLeaser sLeaser, RoomCamera rCam, RoomPalette palette)
        {
            orig(self,sLeaser,rCam,palette);
            bool flag = (modules.TryGetValue(self, out var module));
            if (flag)
            {
                module.ApplyPalette(sLeaser,rCam,palette);
            }
        }

        private void PlayerGraphics_Update(On.PlayerGraphics.orig_Update orig, PlayerGraphics self)
        {
            orig.Invoke(self);
            bool flag = (modules.TryGetValue(self, out var module));
            if (flag)
            {
                module.Update();
            }
        }

        private static void PlayerGraphics_ctor(On.PlayerGraphics.orig_ctor orig, PlayerGraphics self,
            PhysicalObject ow)
        {
            orig(self, ow);
            if (!modules.TryGetValue(self, out _) && self.player.slugcatStats.name == ShockerPlugin.Shocker)
            {
                modules.Add(self, new ShockerPlayerGraphicsModule(self));
            }
            
        }

        private void PlayerGraphics_Reset(On.PlayerGraphics.orig_Reset orig, PlayerGraphics self)
        {
            orig.Invoke(self);
            bool flag = self.player.room != null && self.player.slugcatStats.name == ShockerPlugin.Shocker;            
            bool flag2 = (modules.TryGetValue(self, out var module));
            if (flag2)
            {
                module.atennas[0].Reset(self.player.bodyChunks[0].pos);
                module.atennas[1].Reset(self.player.bodyChunks[0].pos);
            }
        }

        private void PlayerGraphics_AddToContainer(On.PlayerGraphics.orig_AddToContainer orig, PlayerGraphics self, RoomCamera.SpriteLeaser sLeaser, RoomCamera rCam, FContainer newContatiner)
        {
            orig.Invoke(self, sLeaser, rCam, newContatiner);
            bool flag = (modules.TryGetValue(self, out var module));
            if (flag)
            {
                module.AddToContainer(sLeaser, rCam, newContatiner);
            }
        }

        private void PlayerGraphics_InitiateSprites(On.PlayerGraphics.orig_InitiateSprites orig, PlayerGraphics self, RoomCamera.SpriteLeaser sLeaser, RoomCamera rCam)
        {
            orig.Invoke(self, sLeaser, rCam);
            bool flag = (modules.TryGetValue(self, out var module));
            if (flag)
            {
                module.InitiatSprites(sLeaser, rCam);

            }

        }


        private void PlayerGraphics_DrawSprites(On.PlayerGraphics.orig_DrawSprites orig, PlayerGraphics self, RoomCamera.SpriteLeaser sLeaser, RoomCamera rCam, float timeStacker, UnityEngine.Vector2 camPos)
        {
            orig.Invoke(self, sLeaser, rCam, timeStacker, camPos);
            bool flag = (modules.TryGetValue(self, out var module));
            if (flag)
            {
                module.DrawSprites(sLeaser, rCam, timeStacker, camPos);
            }
        }

    }
}
