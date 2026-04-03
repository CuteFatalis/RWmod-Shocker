using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using RWCustom;
using Vector2 = UnityEngine.Vector2;
using System.IO;

namespace Shocker
{
    public class ShockerPlayerGraphicsModule
    {
        public FAtlas atlas;
        public int index;
        public int ropesprite;
        public int atennasprite;
        public int shellsprite;
        public int headshellsprite;
        public int legshellsprite;
        public int spikeSprite;
        public LongAtennas[] atennas;
        public BodyShell[] shells;
        public BackSpike[] backspikes;
        public Color color;
        public PlayerGraphics self;
        public FAtlas tailAtlas;
        public TriangleMesh tailmesh;
        public float movelength;

        public int whiskersprite;
        public Whiskers whiskers;
        public int grabIndex;
        public FSprite grabSprite;

        public ShockerSonar sonar;

        public ShockerPlayerGraphicsModule(PlayerGraphics playerGraphics)
        {
            this.self = playerGraphics;
            //定义两只单独的耳朵
            this.atennas = new LongAtennas[2];
            this.shells = new BodyShell[5];
            this.backspikes = new BackSpike[4];
            this.grabSprite = new FSprite("ShockerBlankScreen");
            this.grabSprite.shader = Custom.rainWorld.Shaders["ShockerGrabShader"];
        }

        public void AddToContainer(RoomCamera.SpriteLeaser sLeaser, RoomCamera rCam, FContainer newContatiner)
        {
            if(grabIndex > 0 && grabIndex < sLeaser.sprites.Length)
            rCam.ReturnFContainer("Foreground").AddChildAtIndex(sLeaser.sprites[grabIndex], 0);

            FContainer fContainer = rCam.ReturnFContainer("Midground");
            if (spikeSprite > 0 && spikeSprite < sLeaser.sprites.Length)
            {
                for (int i = 0; i < 4; i++)
                {
                    fContainer.AddChild(sLeaser.sprites[spikeSprite + i]);
                }
            }

            //把耳朵添加进图层
            bool flag4 = atennasprite > 0 && atennasprite < sLeaser.sprites.Length;
            if (flag4)
            {

                fContainer.AddChild(sLeaser.sprites[atennasprite]);
                fContainer.AddChild(sLeaser.sprites[atennasprite + 1]);
                UnityEngine.Debug.Log("Atennas add to container");
            }

            FContainer fContainer2 = rCam.ReturnFContainer("Midground");

            //将胡须贴图添加至BackgroundShortcuts图层
            //玩家的原有贴图位于更上方的Midground，把胡须添加至较下的图层可以避免遮挡脸部
            //具体该加进哪个图层看自己需要

            bool flag = whiskersprite > 0 && whiskersprite < sLeaser.sprites.Length;
            if (flag)
            {
                for (int i = 0; i < 4; i++)
                {
                    fContainer2.AddChild(sLeaser.sprites[whiskersprite + i]);
                }
            }

            sLeaser.sprites[2].RemoveFromContainer();
            fContainer.AddChild(sLeaser.sprites[2]);

            if (shellsprite > 0 && shellsprite < sLeaser.sprites.Length)
            {
                for (int i = 0; i < this.shells.Length; i++)
                {
                    if (i <= 10)
                    {
                        fContainer2.AddChild(sLeaser.sprites[shellsprite + i]);
                    }                    
                }
                sLeaser.sprites[4].MoveInFrontOfOtherNode(sLeaser.sprites[shellsprite + 2]);
            }

            if (headshellsprite > 0 && headshellsprite < sLeaser.sprites.Length)
            {
                fContainer2.AddChild(sLeaser.sprites[headshellsprite]);
            }

            if (legshellsprite > 0 && legshellsprite < sLeaser.sprites.Length)
            {
                fContainer2.AddChild(sLeaser.sprites[legshellsprite]);
            }
        }

        public void InitiatSprites(RoomCamera.SpriteLeaser sLeaser, RoomCamera rCam)
        {
            //初始化耳朵贴图
            atennasprite = sLeaser.sprites.Length;
            Array.Resize<FSprite>(ref sLeaser.sprites, atennasprite + 2);
            sLeaser.sprites[atennasprite] = TriangleMesh.MakeLongMesh(3, false, true);
            sLeaser.sprites[atennasprite + 1] = TriangleMesh.MakeLongMesh(3, false, true);
            //左耳
            this.atennas[0] = new LongAtennas(self, 0);
            //右耳
            this.atennas[1] = new LongAtennas(self, 1);
            for (int i = 0; i < (sLeaser.sprites[atennasprite] as TriangleMesh).vertices.Length; i++)
            {
                (sLeaser.sprites[atennasprite] as TriangleMesh).verticeColors[i] = Color.red;
                (sLeaser.sprites[atennasprite + 1] as TriangleMesh).verticeColors[i] = Color.red;
            }

            //扩容玩家原本的贴图数组，并为每个胡须贴图赋值
            this.whiskersprite = sLeaser.sprites.Length;
            //想额外添加几个贴图，加号后就写几，多了少了都不行
            Array.Resize<FSprite>(ref sLeaser.sprites, whiskersprite + 4);
            for (int i = 0; i < 4; i++)
            {
                int num = i < 2 ? -1 : 1;
                sLeaser.sprites[whiskersprite + i] = new FSprite("LizardScaleA0");
                sLeaser.sprites[whiskersprite + i].scaleY = 1f;
                //将左边的胡须贴图翻个面，看起来自然些
                sLeaser.sprites[whiskersprite + i].scaleX = 0.4f * num;
                //将胡须贴图的锚点下移至胡须贴图底部
                sLeaser.sprites[whiskersprite + i].anchorY = 0.1f;
            }
            this.whiskers = new Whiskers(self, whiskersprite);

            this.shellsprite = sLeaser.sprites.Length;
            Array.Resize<FSprite>(ref sLeaser.sprites, this.shellsprite + 5);
            for (int i = 0; i < this.shells.Length; i++)
            {
                sLeaser.sprites[this.shellsprite + i] = new FSprite("CentipedeBackShell");
                if (i <= 1)
                {
                    this.shells[i] = new BodyShell(self, this.shellsprite + i, i);
                }
                else
                {
                    this.shells[i] = new BodyShell(self, this.shellsprite + i, 2, i - 2);
                }
            }

            this.headshellsprite = sLeaser.sprites.Length;
            Array.Resize<FSprite>(ref sLeaser.sprites, this.headshellsprite + 1);
            sLeaser.sprites[headshellsprite] = new FSprite("ShellShocker" + sLeaser.sprites[3].element.name);

            this.legshellsprite = sLeaser.sprites.Length;
            Array.Resize<FSprite>(ref sLeaser.sprites, this.legshellsprite + 1);
            sLeaser.sprites[legshellsprite] = new FSprite("ShellShocker" + sLeaser.sprites[4].element.name);

            grabIndex = sLeaser.sprites.Length;
            Array.Resize<FSprite>(ref sLeaser.sprites, sLeaser.sprites.Length + 1);
            sLeaser.sprites[grabIndex] = new FSprite("ShockerBlankScreen");
            sLeaser.sprites[grabIndex].shader = Custom.rainWorld.Shaders["ShockerGrabShader"];

            spikeSprite = sLeaser.sprites.Length;
            Array.Resize<FSprite>(ref sLeaser.sprites, spikeSprite + 4);
            for (int i = 0; i < 4; i++)
            {
                backspikes[i] = new BackSpike(self, i < 2 ? self.legs.pos : self.tail[0].pos, Vector2.up) { index = i};
                sLeaser.sprites[spikeSprite + i] = new CustomFSprite("Futile_White");
            }

            self.AddToContainer(sLeaser, rCam, null);
        }

        public static bool testFlag;
        public void DrawSprites(RoomCamera.SpriteLeaser sLeaser, RoomCamera rCam, float timeStacker, Vector2 camPos)
        {
            sLeaser.sprites[grabIndex].SetAnchor(rCam.levelGraphic.GetAnchor());
            sLeaser.sprites[grabIndex].SetPosition(rCam.levelGraphic.GetPosition());
            //sLeaser.sprites[grabIndex].isVisible = false;

            if (grabSprite._renderLayer != null && sonar != null)
            {
                ShockerPlugin.grabCam.gameObject.SetActive(true);
                ShockerPlugin.grabCam.transform.localPosition = Custom.rainWorld.mainCamera.transform.localPosition;
                ShockerPlugin.grabCam.targetTexture = ShockerPlugin.rt;               
                Graphics.DrawMesh(grabSprite._renderLayer._mesh, grabSprite._renderLayer._meshRenderer.localToWorldMatrix, grabSprite._renderLayer._material, grabSprite._renderLayer._gameObject.layer, ShockerPlugin.grabCam);               
                Shader.SetGlobalTexture("_ShockerMidgroundTex", ShockerPlugin.grabCam.targetTexture);
                ShockerPlugin.rt.Release();
                ShockerPlugin.grabCam.gameObject.SetActive(false);
            }
            
            bool _flag = false;
            for (int i = 0; i < 10; i++)
            {
                bool flag = !sLeaser.sprites[i].element.name.StartsWith(ShockerPlayerGraphic.bodyPartName[i]);
                if (!flag)
                {
                    bool flag2 = (i == 3 || i == 4 || i == 9);
                    if (flag2)
                    {
                        bool flag3 = !sLeaser.sprites[i].element.name.StartsWith("Shocker");
                        if (flag3)
                        {
                            sLeaser.sprites[i].element = Futile.atlasManager.GetElementWithName("Shocker" + sLeaser.sprites[i].element.name);
                        }

                    }
                }
                if (!testFlag && sLeaser.sprites[i]._renderLayer != null)
                {
                    UnityEngine.Debug.Log("Player render queue: " + sLeaser.sprites[i]._renderLayer._material.renderQueue);
                    _flag = true;
                }
            }
            if (_flag && rCam.levelGraphic._renderLayer != null)
            {
                UnityEngine.Debug.Log("Level graph queue: " + rCam.levelGraphic._renderLayer._material.renderQueue);
                testFlag = true;
            }            

            if (headshellsprite > 0 && sLeaser.sprites[headshellsprite] != null)
            {
                //给外套材质样式赋值
                sLeaser.sprites[headshellsprite].element = new FSprite("Shell" + sLeaser.sprites[3].element.name, true).element;
                sLeaser.sprites[headshellsprite].scaleX = sLeaser.sprites[3].scaleX;
                sLeaser.sprites[headshellsprite].scaleY = sLeaser.sprites[3].scaleY;
                //同步外套与脖子一同旋转
                sLeaser.sprites[headshellsprite].rotation = sLeaser.sprites[3].rotation;
                //同步外套坐标至身体处
                sLeaser.sprites[headshellsprite].x = sLeaser.sprites[3].x;
                sLeaser.sprites[headshellsprite].y = sLeaser.sprites[3].y;
                sLeaser.sprites[headshellsprite].anchorX = sLeaser.sprites[3].anchorX;
                sLeaser.sprites[headshellsprite].anchorY = sLeaser.sprites[3].anchorY;
            }

            if (legshellsprite > 0 && sLeaser.sprites[legshellsprite] != null)
            {
                //给外套材质样式赋值
                sLeaser.sprites[legshellsprite].element = new FSprite("Shell" + sLeaser.sprites[4].element.name, true).element;
                sLeaser.sprites[legshellsprite].scaleX = sLeaser.sprites[4].scaleX;
                sLeaser.sprites[legshellsprite].scaleY = sLeaser.sprites[4].scaleY;
                //同步外套与脖子一同旋转
                sLeaser.sprites[legshellsprite].rotation = sLeaser.sprites[4].rotation;
                //同步外套坐标至身体处
                sLeaser.sprites[legshellsprite].x = sLeaser.sprites[4].x;
                sLeaser.sprites[legshellsprite].y = sLeaser.sprites[4].y;
                sLeaser.sprites[legshellsprite].anchorX = sLeaser.sprites[4].anchorX;
                sLeaser.sprites[legshellsprite].anchorY = sLeaser.sprites[4].anchorY;
            }

            //绘制耳朵
            if (this.atennas != null)
            {
                this.atennas[0].Atenna_DrawSprites(sLeaser, timeStacker, camPos, atennasprite);
                this.atennas[1].Atenna_DrawSprites(sLeaser, timeStacker, camPos, atennasprite + 1);
            }

            //调用胡须的绘制步骤
            if (this.whiskers != null)
            {
                whiskers.DrawSprites(sLeaser, rCam, timeStacker, camPos);
            }

            if (this.shells[this.shells.Length - 1] != null)
            {
                for (int i = 0; i < this.shells.Length; i++)
                {
                    shells[i].DrawSprites(sLeaser, rCam, timeStacker, camPos);
                }
            }

            if (self.player.Consious && self.player.bodyMode != Player.BodyModeIndex.ZeroG && sLeaser.sprites[legshellsprite] != null)
            {
                Vector2 bodyDir = (self.drawPositions[0, 0] - self.drawPositions[1, 0]).normalized;
                float deg = UnityEngine.Vector2.Angle(bodyDir, Vector2.up);
                if (deg <= 90)
                {
                    sLeaser.sprites[4].MoveInFrontOfOtherNode(sLeaser.sprites[shellsprite + 2]);
                    sLeaser.sprites[legshellsprite].MoveInFrontOfOtherNode(sLeaser.sprites[4]);
                }
                else
                {
                    sLeaser.sprites[4].MoveBehindOtherNode(sLeaser.sprites[1]);
                }
            }

            if (spikeSprite > 0 && sLeaser.sprites[spikeSprite] != null)
            {
                for (int i = 0; i < backspikes.Length; i++)
                {
                    backspikes[i].DrawSprites(sLeaser, timeStacker, camPos, spikeSprite);
                }
            }           
        }

        //非常之简陋的滚UV效果，通过玩家最靠近臀部的一截尾巴与躯干的夹角来决定UV顶点移动的距离，实现简单的旋转效果
        public void Update()
        {
            if (self.player.room != null)
            {
                if ((this.sonar == null || this.sonar.slatedForDeletetion) && grabIndex > 0)
                {
                    this.sonar = new ShockerSonar(self, self.player.room);
                    self.player.room.AddObject(this.sonar);
                }                
            }

            //耳朵物理效果更新
            if (this.atennas[1] != null)
            {
                this.atennas[0].AtennaUpdate();
                this.atennas[1].AtennaUpdate();
            }


            //调用胡须的物理效果计算步骤
            if (this.whiskers != null)
            {
                this.whiskers.Update();
            }

            if (this.shells[this.shells.Length - 1] != null)
            {
                for (int i = 0; i < this.shells.Length; i++)
                {
                    this.shells[i].Update();
                }

            }

            if (this.backspikes != null)
            {
                for (int i = 0; i < backspikes.Length; i++)
                {
                    backspikes[i]?.Update();
                }
            }
        }

        public void ApplyPalette(RoomCamera.SpriteLeaser sLeaser, RoomCamera rCam, RoomPalette palette)
        {
            if (this.headshellsprite > 0 && sLeaser.sprites[headshellsprite] != null)
            {
                sLeaser.sprites[headshellsprite].color = Color.red;
            }

            if (this.legshellsprite > 0 && sLeaser.sprites[legshellsprite] != null)
            {
                sLeaser.sprites[legshellsprite].color = Color.red;
            }
        }

        public class LongAtennas : BodyPart
        {
            public PlayerGraphics self;
            public Vector2[,] atennaPoints;
            public int side;
            public float atennaDeg;

            public LongAtennas(PlayerGraphics playerGraphics, int side) : base(playerGraphics)
            {
                this.self = playerGraphics;
                this.side = side;
                atennaDeg = side == 0 ? -10 : 10;
                /*
                atennaPoints[i,j,k]：可以理解为耳朵的顶点骨架，用来储存耳朵贴图每个网格顶点的位置和速度信息。
                ·每只LongAtennas的贴图为一个由6行2列顶点的网格，i、j分别代表每个顶点对应的列、行；
                ·k的意义：
                    k = 0 时：顶点当前帧的位置；
                    k = 1 时：顶点上一帧的位置；
                    k = 2 时：顶点当前帧的速度。
                */
                this.atennaPoints = new Vector2[6, 3];

            }

            public void Atenna_DrawSprites(RoomCamera.SpriteLeaser sLeaser, float timeStacker, Vector2 camPos, int startsprite)
            {

                //如果你想要耳朵的锚定位置随脑袋旋转发生变化，请用这个biasPos：
                //Vector2 biasPos = 4.5f * (i == 0 ? -1 : 1) * Custom.PerpendicularVector(bodyDir);

                //biasPos: 耳朵的位置偏移，使得两只耳朵不会重叠
                Vector2 biasPos = 1f * (side == 0 ? -1 : 1) * Vector2.right;
                Vector2 bodyDir = (self.player.bodyChunks[0].pos - self.player.bodyChunks[1].pos).normalized;
                for (int j = 0; j < 6; j++)
                {
                    //如果不了解MoveVertices()的用法，推荐看闪卡老师的绘制第一个三角网格的教程视频。
                    //三角网格每个顶点在屏幕上的位置都需要用MoveVertices(int intd，Vector2 pos)来确定，不能直接用其他贴图的pos来确定。
                    //MoveVertices(int intd，Vector2 pos)相当于把网格的第(intd + 1)个顶点固定到pos的位置。
                    Vector2 w;
                    if (j >= 1)
                    {
                        w = AtennaWidth(j) * Custom.PerpendicularVector(this.atennaPoints[j, 0] - this.atennaPoints[j - 1, 0]);
                    }
                    else
                    {
                        w = AtennaWidth(j) * Custom.PerpendicularVector(Custom.DegToVec(IdealAtennaDeg(bodyDir)));
                    }
                    (sLeaser.sprites[startsprite] as TriangleMesh).MoveVertice(j * 2, Vector2.Lerp(this.atennaPoints[j, 1], this.atennaPoints[j, 0], timeStacker) + biasPos + w - camPos);
                    (sLeaser.sprites[startsprite] as TriangleMesh).MoveVertice(j * 2 + 1, Vector2.Lerp(this.atennaPoints[j, 1], this.atennaPoints[j, 0], timeStacker) + biasPos - w - camPos);
                }

            }

            //没有任何物理效果时，每个耳朵网格顶点的初始位置
            public Vector2 IdealAtennaPos(int roll, Vector2 origo, Vector2 dir)
            {
                //如果你的耳朵段数较多，建议用Custom.Bezier之类的函数来确定位置而不是像下面一样手动一个个确定（目移               
                return origo + 4f * roll * dir;
            }

            public float AtennaWidth(int roll)
            {
                Dictionary<int, float> BiasX = new Dictionary<int, float>
                {
                    {0,-0.45f },
                    {1,-0.65f },
                    {2,-0.75f },
                    {3,-0.75f },
                    {4,-0.5f },
                    {5,0f},
                };
                return BiasX[roll];
            }

            public float IdealAtennaDeg(Vector2 bodyDir)
            {
                if (self.player.bodyMode == Player.BodyModeIndex.Crawl || self.player.animation == Player.AnimationIndex.BellySlide || self.player.animation == Player.AnimationIndex.RocketJump)
                {
                    if (self.player.flipDirection > 0)
                    {
                        return side == 0 ? -70 : -55;
                    }
                    else
                    {
                        return side == 0 ? 55 : 70;
                    }
                }
                else if (self.player.bodyMode == Player.BodyModeIndex.Stand && self.player.input[0].x != 0)
                {
                    if (self.player.flipDirection > 0)
                    {
                        return side == 0 ? -45 : -30;
                    }
                    else
                    {
                        return side == 0 ? 30 : 45;
                    }
                }
                else if (self.player.bodyMode == Player.BodyModeIndex.ZeroG)
                {
                    return Custom.VecToDeg(bodyDir) + side == 0 ? -10 : 10;
                }
                else
                {
                    return side == 0 ? -10 : 10;
                }
            }

            public void AtennaUpdate()
            {
                if (self.player.room == null) return;
                //玩家躯干朝向
                Vector2 bodyDir = (self.player.bodyChunks[0].pos - self.player.bodyChunks[1].pos).normalized;
                //玩家脑壳位置
                Vector2 pos = self.head.pos + 1f * (side == 0 ? -1 : 1) * Vector2.right;

                for (int j = 0; j < 6; j++)
                {
                    //将顶点上一帧的位置信息同步至当前帧
                    this.atennaPoints[j, 1] = this.atennaPoints[j, 0];
                    //为当前帧的顶点位置赋予速度
                    this.atennaPoints[j, 0] += this.atennaPoints[j, 2];
                    //使顶点速度每一帧都会自动缓慢削减
                    this.atennaPoints[j, 2] *= 0.8f;
                    //使耳朵反重力上漂（？？
                    this.atennaPoints[j, 2].y += 0.5f * self.player.room.gravity;

                    //每只耳朵的倾斜方向                                               
                    float degBias = this.IdealAtennaDeg(bodyDir) - atennaDeg;
                    atennaDeg += 0.02f * degBias;
                    Vector2 atennaDir = Custom.DegToVec(atennaDeg);


                    //没有任何物理效果时，每个耳朵网格顶点的初始位置
                    //如果你想要耳朵的锚定位置随脑袋旋转发生变化，请用bodyDir替换atennaDir
                    Vector2 vector = this.IdealAtennaPos(j, pos, atennaDir);


                    //顶点越靠近耳朵尖尖，t值越大                       
                    float t = Mathf.InverseLerp(0f, 5f, (float)j);
                    //当前帧的顶点位置偏离初始位置的距离
                    float num = Vector2.Distance(this.atennaPoints[j, 0], vector);
                    //触发顶点向初始位置回弹的临界偏离距离。可以理解为越靠近耳朵尖尖的部分形变越厉害
                    float num2 = Mathf.Lerp(0f, 4.5f, t);
                    //顶点向初始位置回弹的方向
                    Vector2 a = Custom.DirVec(this.atennaPoints[j, 0], vector);

                    //可以理解为每个顶点都与初始位置间连着一根弹簧。num2相当于弹簧初始长度，num-num2相当于弹簧伸缩长度
                    if (num > num2)
                    {
                        //偏移距离与临界偏离距离差值越大，回弹得越快。
                        this.atennaPoints[j, 0] -= (num2 - num) * a;
                        this.atennaPoints[j, 2] -= (num2 - num) * a;
                    }

                }



            }

            //Reset大概是可以防止过通道时贴图闪现或拉丝（？
            public override void Reset(Vector2 resetPoint)
            {
                base.Reset(resetPoint);

                for (int j = 0; j < 6; j++)
                {
                    this.atennaPoints[j, 0] = this.pos;
                    this.atennaPoints[j, 2] = this.vel;
                }

            }
        }

        public class Whiskers
        {
            public PlayerGraphics playerGraphics { get; set; }
            public int startSprite;
            public Vector2[,] tipPoints;
            public Whiskers(PlayerGraphics pGraphics, int startSprite)
            {
                //startSprite：第一个胡须贴图对应的序号
                this.playerGraphics = pGraphics;
                this.startSprite = startSprite;
                this.tipPoints = new Vector2[4, 3];
                //设置每个尖端的初始位置
                for (int i = 0; i < 4; i++)
                {
                    //num：胡须的倾斜角度。竖直向上为0°，向左倾斜为负，向右倾斜为正
                    int num;
                    if (i == 0)
                    {
                        num = -80;
                    }
                    else if (i == 1)
                    {
                        num = -120;
                    }
                    else if (i == 2)
                    {
                        num = 80;
                    }
                    else num = 120;
                    //num2 * bias: 胡须根部的固定点相对玩家头部位置的偏移度。（因为胡须总不该直接从玩家头部的正中央长出来，而应该是头部两侧
                    //num2为-1时向左偏移，反之向右
                    int num2 = i < 2 ? -1 : 1;
                    Vector2 bias = 5f * Vector2.right;
                    //Custom.DegToVec(float ang)：将角度值ang转化为对应的方向向量。（别忘了“using RWCustom;”
                    this.tipPoints[i, 0] = this.playerGraphics.head.pos + num2 * bias + 15f * Custom.DegToVec(num);
                    this.tipPoints[i, 2] = Vector2.zero;
                }
            }

            //没有任何物理效果的情况下（即理想状态下）胡须尖端的位置，即胡须的理想位置（本例中设置为和尖端的初始位置一致
            public Vector2 IdealWhiskerPos(int index, Vector2 headPos)
            {
                int num2 = index < 2 ? -1 : 1;
                Vector2 bias = 5f * Vector2.right;
                int num;
                if (index == 0)
                {
                    num = -80;
                }
                else if (index == 1)
                {
                    num = -120;
                }
                else if (index == 2)
                {
                    num = 80;
                }
                else
                {
                    num = 120;
                }
                return headPos + num2 * bias + 15f * Custom.DegToVec(num);
            }

            //胡须duang duang的物理效果
            public void Update()
            {
                //玩家本身不存在时，不进行后续的操作
                if (this.playerGraphics.owner == null)
                {
                    return;
                }

                Vector2 headPos = this.playerGraphics.head.pos;
                for (int i = 0; i < 4; i++)
                {
                    //同步上一帧的尖端位置
                    this.tipPoints[i, 1] = this.tipPoints[i, 0];
                    //更新当前帧的位置（因为每一帧位置都应当受速度影响而发生改变
                    this.tipPoints[i, 0] += this.tipPoints[i, 2];
                    //使尖端的速度每帧都发生衰减，不然胡须会变成永动机（？
                    this.tipPoints[i, 2] *= 0.999f;
                    //使尖端受到重力加速度的影响，重力乘以的倍率越大，尖端受到的重力效果越明显
                    this.tipPoints[i, 2].y -= 0.3f * playerGraphics.owner.gravity;

                    //发生回弹时，胡须尖端的回弹方向
                    Vector2 dir = Custom.DirVec(this.tipPoints[i, 0], this.IdealWhiskerPos(i, headPos));
                    //胡须尖端的实际位置与理想状态下位置间的偏移量
                    float dist = Custom.Dist(this.tipPoints[i, 0], this.IdealWhiskerPos(i, headPos));

                    //如果尖端的偏移量大于3f（大概是rw中三个像素点的长度），则胡须尖端的实际位置会
                    //向着理想状态下的位置发生回弹
                    if (!Custom.DistLess(this.tipPoints[i, 0], this.IdealWhiskerPos(i, headPos), 3f))
                    {
                        this.tipPoints[i, 0] += 0.5f * dir * (dist - 3f);
                        this.tipPoints[i, 2] += 0.5f * dir * (dist - 3f);
                    }
                }
            }

            //绘制胡须
            public void DrawSprites(RoomCamera.SpriteLeaser sLeaser, RoomCamera rCam, float timeStacker, Vector2 camPos)
            {
                for (int i = 0; i < 4; i++)
                {
                    int num = i < 2 ? -1 : 1;
                    Vector2 bias = 5f * Vector2.right;

                    //确定胡须贴图的位置（真实位置转化为绘制位置一定要记得减去一个camPos
                    //Vector2 pos：胡须根部的固定位置
                    //Vector2.Lerp(this.playerGraphics.head.lastPos, this.playerGraphics.head.pos, timeStacker)：即k帧操作，使绘制位置在上一帧和
                    //当前帧之间平滑过渡，而不会看起来一卡一卡（这样即使用开发者的减速看运动也依然丝滑
                    Vector2 pos = Vector2.Lerp(this.playerGraphics.head.lastPos, this.playerGraphics.head.pos, timeStacker) - camPos + num * bias;
                    sLeaser.sprites[this.startSprite + i].SetPosition(pos);

                    //确定胡须贴图的倾斜方向
                    Vector2 deg = Vector2.Lerp(this.tipPoints[i, 1], this.tipPoints[i, 0], timeStacker) - camPos - pos;
                    //Custom.VecToDeg(Vector2 v): 将向量v转化为对应的角度值
                    sLeaser.sprites[this.startSprite + i].rotation = Custom.VecToDeg(deg);
                }
            }
        }

        public class BodyShell
        {
            public PlayerGraphics self { get; set; }
            public int startSprite;
            public int anchorPart;
            public int anchorTail;
            public bool facingRight;
            public bool shifting;
            public Vector2[,] shell;
            public float lastShellScale;
            public float shellScale;
            public float shellBias;
            public float tailW;
            public Vector2 shellDir;
            public Vector2 lastShellDir;

            public BodyShell(PlayerGraphics playerGraphics, int startSprite, int anchorPart)
            {
                this.self = playerGraphics;
                this.startSprite = startSprite;
                this.anchorPart = anchorPart;
                this.shell = new Vector2[1, 2];
            }

            public BodyShell(PlayerGraphics playerGraphics, int startSprite, int anchorPart, int anchorTail)
            {
                this.self = playerGraphics;
                this.startSprite = startSprite;
                this.anchorPart = anchorPart;
                this.shell = new Vector2[1, 2];
                this.anchorTail = anchorTail;
                this.tailW = self.tail[this.anchorTail] != null ? self.tail[this.anchorTail].rad : 0;
            }

            public void Update()
            {
                if (self.owner == null)
                {
                    return;
                }

                bool lastFacingRight = this.facingRight;
                this.shifting = lastFacingRight != this.facingRight;
                this.facingRight = self.player.flipDirection > 0;
                this.lastShellDir = this.shellDir;

                if (this.anchorPart <= 1)
                {
                    this.shellDir = Custom.DirVec(self.drawPositions[1, 0], self.head.pos);
                }
                else
                {
                    if (this.anchorTail == 0)
                    {
                        this.shellDir = (self.tail[0].pos - self.drawPositions[1, 0]).normalized;
                    }

                    else
                    {
                        if (self.tail.Length > this.anchorTail)
                        {
                            this.shellDir = (self.tail[this.anchorTail].pos - self.tail[this.anchorTail - 1].pos).normalized;
                        }
                        else
                        {
                            this.shellDir = Vector2.zero;
                        }
                    }
                }

                for (int i = 0; i < this.shell.GetLength(0); i++)
                {
                    float ang;
                    if (self.player.Consious && self.player.bodyMode != Player.BodyModeIndex.ZeroG)
                    {
                        if (this.anchorPart <= 1)
                        {
                            ang = Vector2.Angle(Vector2.up, shellDir);
                        }
                        else
                        {
                            ang = Vector2.Angle(Vector2.down, shellDir);
                        }
                    }
                    else
                    {
                        ang = 0;
                    }

                    this.shell[i, 1] = this.shell[i, 0];

                    if (this.anchorPart <= 1)
                    {
                        this.shellBias = 7.2f * (1 - ang / 180) * (this.facingRight ? 1 : -1);
                    }
                    else
                    {
                        if (self.tail.Length > this.anchorTail)
                        {
                            this.shellBias = self.tail[anchorTail].rad * (1 - ang / 180) * (this.facingRight ? 1 : -1);
                        }
                        else
                        {
                            this.shellBias = 0;
                        }
                    }

                    float num = this.shellBias + 1.2f * Mathf.Pow((1 - ang / 180), 1.6f) * (this.facingRight ? 1 : -1);
                    Vector2 pos;
                    if (this.anchorPart == 0)
                    {
                        pos = self.head.pos - 8.8f * shellDir + 0.85f * num * Custom.PerpendicularVector(shellDir);
                    }
                    else if (this.anchorPart == 1)
                    {
                        pos = self.head.pos - 18f * shellDir + 0.85f * num * Custom.PerpendicularVector(shellDir);
                    }
                    else
                    {
                        if (this.anchorTail == 0)
                        {
                            pos = Vector2.Lerp(self.drawPositions[1, 0], self.tail[0].pos, 0.4f) - num * Custom.PerpendicularVector(shellDir);
                        }
                        else
                        {
                            if (self.tail.Length > this.anchorTail)
                            {
                                pos = Vector2.Lerp(self.tail[this.anchorTail].pos, self.tail[this.anchorTail - 1].pos, 0.3f) - num * Custom.PerpendicularVector(shellDir);
                            }
                            else
                            {
                                pos = self.drawPositions[1, 0];
                            }
                        }
                    }
                    this.shell[i, 0] = pos;
                    this.lastShellScale = this.shellScale;
                    if (this.anchorPart != 2)
                    {
                        this.shellScale = Mathf.Lerp(0.15f, 0.9f, Mathf.InverseLerp(0f, 180f, ang)) + 0.1f * Mathf.Pow((1 - ang / 180), 1.2f);
                    }
                    else
                    {
                        this.shellScale = (this.tailW / 6f) * Mathf.Lerp(0.1f, 0.9f, Mathf.InverseLerp(0f, 180f, ang)) + 0.1f * Mathf.Pow((1 - ang / 180), 1.2f);
                    }

                }
            }

            public void DrawSprites(RoomCamera.SpriteLeaser sLeaser, RoomCamera rCam, float timeStacker, Vector2 camPos)
            {
                for (int i = 0; i < this.shell.GetLength(0); i++)
                {
                    sLeaser.sprites[this.startSprite + i].color = Color.red;

                    if (!shifting)
                    {
                        sLeaser.sprites[this.startSprite + i].SetPosition(Vector2.Lerp(this.shell[i, 1], this.shell[i, 0], timeStacker) - camPos);
                    }
                    else
                    {
                        sLeaser.sprites[this.startSprite + i].SetPosition(this.shell[i, 0] - camPos);
                    }

                    Vector2 tailDir;
                    if (self.tail.Length > this.anchorTail)
                    {
                        if (this.anchorTail == 0)
                        {
                            tailDir = (self.tail[0].pos - self.drawPositions[1, 0]).normalized;
                        }
                        else
                        {
                            tailDir = (self.tail[this.anchorTail].pos - self.tail[this.anchorTail - 1].pos).normalized;
                        }
                    }
                    else
                    {
                        tailDir = Vector2.zero;
                    }

                    if (this.anchorPart != 2)
                    {
                        sLeaser.sprites[this.startSprite + i].rotation = sLeaser.sprites[0].rotation;
                    }
                    else
                    {
                        sLeaser.sprites[this.startSprite + i].rotation = Custom.VecToDeg(tailDir);
                    }

                    sLeaser.sprites[this.startSprite + i].scaleX = 0.8f * Mathf.Lerp(this.lastShellScale, this.shellScale, timeStacker);

                    if (this.anchorPart <= 1)
                    {
                        sLeaser.sprites[this.startSprite + i].scaleY = 0.64f;
                    }
                    else
                    {
                        if (this.anchorTail == 0)
                        {
                            sLeaser.sprites[this.startSprite + i].scaleY = 0.6f * Mathf.InverseLerp(0f, 5f, self.tail[this.anchorTail].rad);
                        }
                        else
                        {
                            if (self.tail.Length > this.anchorTail)
                            {
                                sLeaser.sprites[this.startSprite + i].scaleY = 0.72f * Mathf.InverseLerp(0f, 5f, self.tail[this.anchorTail].rad);
                            }
                            else
                            {
                                sLeaser.sprites[this.startSprite + i].scaleY = 0;
                            }
                        }

                    }
                }
            }
        }

        public class BackSpike
        {
            public PlayerGraphics self { get; set; }
            public float flip;
            public float shrink = 1f;
            public Vector2[] anchorPos;
            public Vector2[] direction;
            public int index;

            public BackSpike(PlayerGraphics playerGraphics, Vector2 initPos, Vector2 initDir)
            {
                self = playerGraphics;
                anchorPos = new Vector2[2];
                anchorPos[0] = initPos;
                anchorPos[1] = initPos;
                direction = new Vector2[2];
                direction[0] = initDir;
                direction[1] = initDir;
            }

            public void DrawSprites(RoomCamera.SpriteLeaser sLeaser, float timeStacker, Vector2 camPos, int spikeSprite)
            {
                if (index <= 1)
                {
                    Vector2 headPos = Vector2.Lerp(self.head.lastPos, self.head.pos, timeStacker);
                    Vector2 legPos = Vector2.Lerp(self.legs.lastPos, self.legs.pos, timeStacker);


                    anchorPos[0] = (Vector2.Lerp(headPos, Vector2.Lerp(self.legs.lastPos, self.legs.pos, timeStacker), index == 0? 0.24f : 0.75f) - camPos);
                    direction[0] = Custom.PerpendicularVector(headPos - (index == 0? legPos : self.tail[0].pos)) * self.player.flipDirection;
                    flip = Mathf.InverseLerp(90f, 0f, Mathf.Abs(Custom.VecToDeg(headPos - legPos) - 90f));
                }
                else
                {
                    try
                    {
                        Vector2 tailPos_0 = Vector2.Lerp(self.tail[0].lastPos, self.tail[0].pos, timeStacker);
                        Vector2 tailPos_1 = Vector2.Lerp(self.tail[1].lastPos, self.tail[1].pos, timeStacker);
                        Vector2 tailPos_2 = Vector2.Lerp(self.tail[2].lastPos, self.tail[2].pos, timeStacker);
                        float tailDeg_0 = Custom.VecToDeg(tailPos_0 - tailPos_1);
                        float tailDeg_1 = Custom.VecToDeg(tailPos_1 - tailPos_2);

                        anchorPos[0] = ((index == 2 ? Vector2.Lerp(tailPos_0, tailPos_1, 0.5f) : Vector2.Lerp(tailPos_1, tailPos_2, 0.5f)) - camPos);
                        if (index == 2)
                        {
                            Vector2 dir_0 = Custom.PerpendicularVector(tailPos_0 - tailPos_1);
                            direction[0] = dir_0 * (tailDeg_0 < 0 || tailDeg_0 > 180 ? -1f : 1f);
                            flip = Mathf.InverseLerp(90f, 0f, Custom.VecToDeg(tailPos_0 - tailPos_1) - 90f);
                        }
                        else
                        {
                            Vector2 dir_1 = Custom.PerpendicularVector(tailPos_1 - tailPos_2);
                            direction[0] = dir_1 * (tailDeg_1 < 0 || tailDeg_1 > 180 ? -1f : 1f);
                            flip = Mathf.InverseLerp(90f, 0f, Custom.VecToDeg(tailPos_1 - tailPos_2) - 90f);
                        }
                    }
                    catch (Exception ex)
                    {
                        UnityEngine.Debug.LogException(ex);
                        anchorPos[0] = Vector2.Lerp(self.tail[0].lastPos, self.tail[0].pos, timeStacker) - camPos;
                        flip = 0f;
                    }
                }

                float len = 20f * flip;
                float wid = 1.5f;
                Vector2 anchor = Vector2.Lerp(anchorPos[1], anchorPos[0], timeStacker);
                Vector2 dir = Vector2.Lerp(direction[1], direction[0], timeStacker);
                Vector2 vec = anchor + dir * len;
                Vector2 vec2 = Custom.PerpendicularVector(dir);

                (sLeaser.sprites[spikeSprite + index] as CustomFSprite).MoveVertice(0, vec);
                (sLeaser.sprites[spikeSprite + index] as CustomFSprite).MoveVertice(1, vec);
                (sLeaser.sprites[spikeSprite + index] as CustomFSprite).MoveVertice(2, anchor + vec2 * wid);
                (sLeaser.sprites[spikeSprite + index] as CustomFSprite).MoveVertice(3, anchor - vec2 * wid);
                
            }

            public void Update()
            {
                anchorPos[1] = anchorPos[0];
                direction[1] = direction[0];
            }
        }
    }
}

public class ShockerSonar : CosmeticSprite
{
    public PlayerGraphics bindPlayer { get; set; }
    public ShockerSonar(PlayerGraphics bindPlayer, Room room)
    {
        this.room = room;
        this.bindPlayer = bindPlayer;
    }

    public override void InitiateSprites(RoomCamera.SpriteLeaser sLeaser, RoomCamera rCam)
    {
        sLeaser.sprites = new FSprite[2];
        sLeaser.sprites[0] = new FSprite("Futile_White");
        sLeaser.sprites[0].shader = Custom.rainWorld.Shaders["SonarViewField"];
        sLeaser.sprites[0].scale = 25;
        sLeaser.sprites[1] = new FSprite("Futile_White");
        sLeaser.sprites[1].shader = Custom.rainWorld.Shaders["SonarTerrainView"];
        sLeaser.sprites[1].scale = 25;
        this.AddToContainer(sLeaser, rCam, rCam.ReturnFContainer("GrabShaders"));
    }

    public override void AddToContainer(RoomCamera.SpriteLeaser sLeaser, RoomCamera rCam, FContainer newContatiner)
    {
        newContatiner.AddChild(sLeaser.sprites[0]);
        newContatiner.AddChild(sLeaser.sprites[1]);
    }

    public override void DrawSprites(RoomCamera.SpriteLeaser sLeaser, RoomCamera rCam, float timeStacker, Vector2 camPos)
    {
        base.DrawSprites(sLeaser, rCam, timeStacker, camPos);
        if (slatedForDeletetion)
        {
            Destroy();
            return;
        }
        if (sLeaser.sprites[0]._renderLayer != null && sLeaser.sprites[1]._renderLayer != null)
        {
            sLeaser.sprites[0]._renderLayer._material.renderQueue = rCam.levelGraphic._renderLayer._material.renderQueue + 1;
            sLeaser.sprites[1]._renderLayer._material.renderQueue = rCam.levelGraphic._renderLayer._material.renderQueue + 2;
            //UnityEngine.Debug.Log("Sonar1: " + sLeaser.sprites[0]._renderLayer._material.renderQueue);
            //UnityEngine.Debug.Log("Sonar2: " + sLeaser.sprites[1]._renderLayer._material.renderQueue);
        }
        if(bindPlayer != null)
        {
            sLeaser.sprites[0].SetPosition(Vector2.Lerp(bindPlayer.drawPositions[0, 1], bindPlayer.drawPositions[0, 0], timeStacker) - camPos);
            sLeaser.sprites[1].SetPosition(Vector2.Lerp(bindPlayer.drawPositions[0, 1], bindPlayer.drawPositions[0, 0], timeStacker) - camPos);
            sLeaser.sprites[0].color = new Color(0, 0, 0.6f);
            sLeaser.sprites[1].color = new Color(0, 0, 0.6f);
        }
    }

    public override void Destroy()
    {
        base.Destroy();
        RemoveFromRoom();
        slatedForDeletetion = true;
        bindPlayer = null;
    }

    public override void Update(bool eu)
    {
        base.Update(eu);
        if (bindPlayer == null || bindPlayer.player.room == null || bindPlayer.player.room != this.room)
        {
            Destroy();
        }
    }
}
