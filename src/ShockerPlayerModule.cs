using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using RWCustom;
using MoreSlugcats;
using Random = UnityEngine.Random;

namespace Shocker
{
    public class ShockerPlayerModule
    {
        public Player self;
        public readonly bool _IsShocker;
        public int centiIgnoreCounter;
        public int scareCounter;
        public bool isPanic;
        public Vector2 fleeDir;

        public ShockerPlayerModule(Player player)
        {
            self = player;
            _IsShocker = ShockerPlugin.IsShocker.TryGet(self, out _IsShocker);
            fleeDir = Vector2.zero;
        }

        public void Update()
        {
            if (centiIgnoreCounter > 0)
            {
                centiIgnoreCounter--;
            }

            if (scareCounter > 0)
            {
                scareCounter--;
            }

            isPanic = scareCounter > 0;

            if (Input.GetKey(KeyCode.K))
            {
                scareCounter = 300;
            }

            if (isPanic)
            {
                self.Blink(20);
            }

            if (self.room != null && self.room.updateList != null)
            {
                if (self.room.updateList.Count == 0) return;
                for (int i = 0; i < self.room.updateList.Count; i++)
                {
                    if (self.room.updateList[i] is FirecrackerPlant.ScareObject && (self.room.updateList[i] as FirecrackerPlant.ScareObject).lifeTime < 200)
                    {
                        if (!isPanic)
                        {
                            scareCounter = 150;
                            isPanic = true;
                        }
                    }
                }
            }

        }

        public void InputUpdate()
        {
            if (!isPanic)
            {
                fleeDir = Vector2.zero;
                return;
            }

            if (self.room != null && self.room.updateList != null)
            {
                if (self.room.updateList.Count == 0) return;
                for (int i = 0; i < self.room.updateList.Count; i++)
                {
                    if (self.room.updateList[i] is FirecrackerPlant.ScareObject && (self.room.updateList[i] as FirecrackerPlant.ScareObject).lifeTime < 200)
                    {
                        fleeDir += (self.DangerPos - (self.room.updateList[i] as FirecrackerPlant.ScareObject).pos).normalized;
                    }
                }
            }

            Vector2 v = 5 * fleeDir.normalized;
            self.input[0].x = Mathf.CeilToInt(v.x);
            self.input[0].y = Mathf.CeilToInt(v.y);
            if (self.input[0].x > 1 || self.input[0].x < -1)
            {
                self.input[0].x = self.input[0].x > 0 ? 1 : -1;
            }

            if (self.bodyMode != Player.BodyModeIndex.CorridorClimb)
            {
                if (self.input[0].y > 1 || self.input[0].y < -1)
                {
                    self.input[0].y = self.input[0].y > 0 ? 1 : -1;
                }
            }
            
            //防止低头行走
            if (self.bodyMode == Player.BodyModeIndex.Stand && (self.input[0].y != 0 && !self.room.GetTile(self.DangerPos).AnyBeam))
            {
                self.input[0].y = 0;
            }

            //防止平地爬行
            if (self.bodyMode == Player.BodyModeIndex.Crawl)
            {                
                self.input[0].y = self.feetStuckPos != null? 1 : 0;                         
            }

            //自动跳跃
            if (Mathf.Abs(self.mainBodyChunk.vel.x) < 1.5f && self.input[0].x != 0 && self.bodyMode == Player.BodyModeIndex.WallClimb)
            {
                if (Random.value < 0.1f)
                {
                    self.input[0].jmp = true;
                }
                else
                {
                    self.input[0].jmp = false;
                }
            }

            //杆上越过障碍
            if (Mathf.Abs(self.mainBodyChunk.vel.x) < 1.3f && self.input[0].x != 0 && self.animation == Player.AnimationIndex.StandOnBeam && 
                (self.room.GetTile(self.DangerPos + 10f * Vector2.right).Solid)|| (self.room.GetTile(self.DangerPos + 10f * Vector2.left).Solid))
            {
                self.input[0].jmp = true;
            }
            //管道
            if (self.bodyMode == Player.BodyModeIndex.CorridorClimb)
            {
                if (self.input[0].y > 0 && self.room.GetTile(self.DangerPos + 10 * Vector2.down).Solid)
                {
                    self.input[0].jmp = false;
                }
                if (!self.room.GetTile(self.DangerPos + 10 * Vector2.down).Solid && self.input[0].y < 0)
                {
                    self.input[0].jmp = true;
                }                
            }
            //水平杆子上自动上杆
            if (self.animation == Player.AnimationIndex.HangFromBeam)
            {
                if (self.input[1].y > 0)
                {
                    self.input[0].y = 0;
                }
                else
                {
                    self.input[0].y = 1;
                }
            }
            //自动下杆
            if (self.bodyMode == Player.BodyModeIndex.ClimbingOnBeam && fleeDir.y < 0)
            {
                self.input[0].y = -1;
            }

            /*
            Vector2 vector = Custom.RNV();
            int num = Random.value > 0.5 ? -1 : 1;
            int num2 = Random.value > 0.5 ? -1 : 1;
            self.input[0].x = num * Mathf.CeilToInt(vector.x);
            self.input[0].y = num2 * Mathf.CeilToInt(vector.y);
            */
        }

        public class ScarePoint : UpdatableAndDeletable
        {
            public int lifeTime;
            public Vector2 pos;
            public ScarePoint(Vector2 pos)
            {
                this.lifeTime = 700;
                this.pos = pos;
            }

            public override void Update(bool eu)
            {
                base.Update(eu);
                if (this.lifeTime > 0)
                {
                    this.lifeTime--;
                }

                if (this.lifeTime == 0)
                {
                    this.Destroy();
                    this.RemoveFromRoom();
                    this.slatedForDeletetion = true;
                }
            }
        }

        public class ScarePointMap
        {
            public static List<Vector2> ScarePoints;
            public static List<ScarePoint> scarePoints;
            public ScarePointMap()
            {
                ScarePoints = new List<Vector2>();
                scarePoints = new List<ScarePoint>();
            }
           
        }
    }
}
