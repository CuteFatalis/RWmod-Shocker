using System;
using BepInEx;
using UnityEngine;
using SlugBase.Features;
using static SlugBase.Features.FeatureTypes;
using System.Runtime.CompilerServices;
using MoreSlugcats;
using RWCustom;
using Random = UnityEngine.Random;

namespace Shocker
{
    [BepInPlugin(MOD_ID,"The Shocker","0.1.0")]
    class ShockerPlugin : BaseUnityPlugin
    {
        private const string MOD_ID = "author.Shocker";
        public static ShockerRemixMenu option;
        #region
        public static readonly SlugcatStats.Name Shocker = new SlugcatStats.Name("Shocker", false);
        public static ConditionalWeakTable<Player, ShockerPlayerModule> module = new ConditionalWeakTable<Player, ShockerPlayerModule>();
        public static readonly PlayerFeature<bool> IsShocker = PlayerBool("IsShocker");

        public ShockerPlayerGraphic playerGraphic = new ShockerPlayerGraphic();
        public ShockerPlayerModule.ScarePointMap scarePointMap = new ShockerPlayerModule.ScarePointMap();

        public static Shader SonarViewField;
        public static Shader SonarTerrainView;
        public static Shader ShockerGrabShader;

        public static Texture2D blankScreen;
        public static Camera grabCam;
        #endregion

        public void OnEnable()
        {
            On.RainWorld.OnModsInit += new On.RainWorld.hook_OnModsInit(this.RainWorld_OnModsInit);
            #region
            //On.Player.Update += AirJump_Update;
            On.RainWorld.OnModsInit += Extras.WrapInit(LoadResources);
            

            // Put your custom hooks here!
            On.Player.Update += Module_Update;
            On.Player.checkInput += Player_checkInput;
            On.Player.MovementUpdate += Player_MovementUpdate;
            On.FirecrackerPlant.ScareObject.Update += ScareObject_Update;
            On.Futile.Init += Futile_Init;

            playerGraphic.Hook();
            SonarEffect sonarEffect = new SonarEffect();
            sonarEffect.Hook();
            ShockerPlayer.Hooks();
            #endregion
        }

        public static RenderTexture rt = new RenderTexture(1366, 768, 0, RenderTextureFormat.ARGB32);
        private void Futile_Init(On.Futile.orig_Init orig, Futile self, FutileParams futileParams)
        {
            orig(self, futileParams);
            GameObject grabCamHolder = new GameObject("Shocker Cam Holder");
            grabCamHolder.transform.parent = transform;
            grabCam = grabCamHolder.AddComponent<Camera>();
            grabCam.tag = "";
            grabCam.name = "Shocker Grab grabCam";
            grabCam.backgroundColor = new Color(0f, 0f, 0f, 0f);
            grabCam.clearFlags = CameraClearFlags.Color;
            grabCam.cullingMask = (self._camera.cullingMask & ~LayerMask.GetMask(new string[]
            {
                "UI"
            }));
            grabCam.nearClipPlane = 0f;
            grabCam.farClipPlane = 500f;
            grabCam.depth = 100f;
            grabCam.allowHDR = false;
            grabCam.allowMSAA = false;
            grabCam.allowDynamicResolution = false;
            grabCam.useOcclusionCulling = false;
            grabCam.targetTexture = null;
            grabCam.orthographic = true;
            grabCam.orthographicSize = (float)(Futile.screen.pixelHeight / 2) * Futile.displayScaleInverse;
            float x = (Futile.screen.originX - 0.5f) * (float)(-(float)Futile.screen.pixelWidth) * Futile.displayScaleInverse + Futile.screenPixelOffset.x;
            float y = (Futile.screen.originY - 0.5f) * (float)(-(float)Futile.screen.pixelHeight) * Futile.displayScaleInverse - Futile.screenPixelOffset.y;
            grabCam.transform.localPosition = new Vector3(x, y, -10f);
            //grabCam.gameObject.SetActive(false);

            //self._camera.backgroundColor = Color.blue;
        }

        private void Player_MovementUpdate(On.Player.orig_MovementUpdate orig, Player self, bool eu)
        {
            orig(self,eu);
            if (self.slugcatStats.name == Shocker)
            {
                self.bodyChunkConnections[0].distance *= 1.2f;

                if (self.bodyMode == Player.BodyModeIndex.Crawl)
                {
                    if (Mathf.Abs(self.mainBodyChunk.vel.x) < 20f)
                    {
                        self.mainBodyChunk.vel += new Vector2(self.input[0].x, 0);
                        self.bodyChunks[1].vel += new Vector2(self.input[0].x, 0);
                    }

                }
            }
        }

        private void ScareObject_Update(On.FirecrackerPlant.ScareObject.orig_Update orig, FirecrackerPlant.ScareObject self, bool eu)
        {
            orig(self,eu);
            /*
            if (!self.slatedForDeletetion && PlayerModule.ScarePointMap.ScarePoints != null)
            {
                if (!PlayerModule.ScarePointMap.ScarePoints.Contains(self.pos))
                {
                    PlayerModule.ScarePointMap.ScarePoints.Add(self.pos);
                    if (self.room != null)
                    {
                        self.room.AddObject(new PlayerModule.ScarePoint(self.pos));
                    }
                }
            }
            */
        }

        private void Player_checkInput(On.Player.orig_checkInput orig, Player self)
        {
            orig(self);
            if (module.TryGetValue(self, out var _module))
            {
                //_module.InputUpdate();
            }
        }

        private void RainWorld_OnModsInit(On.RainWorld.orig_OnModsInit orig, RainWorld self)
        {
            orig(self);
            try
            {
                option = new ShockerRemixMenu();
                MachineConnector.SetRegisteredOI(MOD_ID, option);
            }
            catch (Exception arg)
            {
                Debug.Log(string.Format("Test options failed init error {0}{1}", option, arg));
            }
        }

        
        private void Module_Update(On.Player.orig_Update orig, Player self, bool eu)
        {
            orig.Invoke(self, eu);
            bool flag = module.TryGetValue(self, out var _module);
            if (flag)
            {
                if (self.room == null)
                {
                    return;
                }
                else
                {
                    _module.Update();
                }
            }

        }

  

        // Load any resources, such as sprites or sounds
        private void LoadResources(RainWorld rainWorld)
        {
            Futile.atlasManager.LoadAtlas("atlases/ShellHead");
            Futile.atlasManager.LoadAtlas("atlases/ShellPHead");
            Futile.atlasManager.LoadAtlas("atlases/ShockerHead");
            Futile.atlasManager.LoadAtlas("atlases/ShockerPHead");
            Futile.atlasManager.LoadAtlas("atlases/ShellShockerLegs");
            Futile.atlasManager.LoadAtlas("atlases/ShockerLegs");
            Futile.atlasManager.LoadAtlas("atlases/ShockerFace");
            try
            {
                AssetBundle ab = AssetBundle.LoadFromFile(AssetManager.ResolveFilePath("assets/shockershader"));
                SonarViewField = ab.LoadAsset<Shader>("Assets/SonarViewField.shader");
                SonarTerrainView = ab.LoadAsset<Shader>("Assets/SonarTerrainView.shader");
                ShockerGrabShader = ab.LoadAsset<Shader>("Assets/ShockerGrabShader.shader");
                rainWorld.Shaders.Add("SonarViewField", FShader.CreateShader("SonarViewField", SonarViewField));
                rainWorld.Shaders.Add("SonarTerrainView", FShader.CreateShader("SonarTerrainView", SonarTerrainView));
                rainWorld.Shaders.Add("ShockerGrabShader", FShader.CreateShader("ShockerGrabShader", ShockerGrabShader));

                blankScreen = new Texture2D((int)Custom.rainWorld.options.ScreenSize.x, (int)Custom.rainWorld.options.ScreenSize.y, TextureFormat.ARGB32, false);
                blankScreen.filterMode = FilterMode.Point;
                Futile.atlasManager.LoadAtlasFromTexture("ShockerBlankScreen", blankScreen, false);
            }
            catch (Exception ex)
            {
                UnityEngine.Debug.LogException(ex);
            }
        }



    }
}