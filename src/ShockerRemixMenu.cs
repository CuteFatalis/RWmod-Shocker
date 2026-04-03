using UnityEngine;
using RWCustom;
using Menu.Remix.MixedUI;

namespace Shocker
{
    public class ShockerRemixMenu : OptionInterface
    {
        //创建所需的Configurable<T>变量
        public Configurable<bool> cfgCanAirJump;
        public Configurable<float> cfgJumpPower_float;
        public Configurable<int> cfgJumpPower_int;
        public Configurable<KeyCode> cfgAirJumpKey;
        public UIelement[] myUI1;
        public UIelement[] myUI2;
        
        public ConfigurableInfo configInfo;

        public ShockerRemixMenu() 
        {
            this.configInfo = null;
            //为创建的Configurable<T>变量赋值
            this.cfgCanAirJump = this.config.Bind<bool>("Test_CanAirJump",true,this.configInfo);
            this.cfgJumpPower_float = this.config.Bind<float>("Test_JumpPowFloat",30f,this.configInfo);
            this.cfgJumpPower_int = this.config.Bind<int>("Test_JumpPowInt", 30,this.configInfo);
            this.cfgAirJumpKey = this.config.Bind<KeyCode>("Test_AirJumpKey", KeyCode.A,this.configInfo);
        }

        public override void Initialize()
        {
            base.Initialize();
            //用于调用游戏内文本翻译的方法
            InGameTranslator inGameTranslator = Custom.rainWorld.inGameTranslator;

            //定义各个菜单子页面，并将其添加至子页面数组this.Taps中
            //this.Taps来自基类OptionInterface，无需手动定义
            OpTab opTab = new OpTab(this, inGameTranslator.Translate("Balance"));
            OpTab opTab1 = new OpTab(this, inGameTranslator.Translate("Control"));
            this.Tabs = new OpTab[]
            {
                opTab,
                opTab1
            };

            //在UI元素数组中添加所需的UI元素
            this.myUI1 = new UIelement[]
            {
                new OpLabel(10f, 550f, inGameTranslator.Translate("Balance Adjustment"), true),
                new OpLabel(10f, 500f, inGameTranslator.Translate("Enable Air Jump"), false),
                new OpCheckBox(this.cfgCanAirJump, new Vector2(130f, 500f)),
                new OpLabel(20f, 470f, inGameTranslator.Translate("Adjust the int value of air jump power"), false),
                new OpSlider(this.cfgJumpPower_int, new Vector2(10f, 430f), 5f, false)
                {
                    max = 100,
                    min = 0
                },
                new OpLabel(20f, 400f, inGameTranslator.Translate("Adjust the float value of air jump power"), false),
                new OpFloatSlider(this.cfgJumpPower_float, new Vector2(10f, 360f), 450, (byte)(0.1), false)
                {
                    max = 100,
                    min = 0
                },
            };

            this.myUI2 = new UIelement[]
            {
                new OpLabel(10f, 550f, inGameTranslator.Translate("Control Adjustment"), true),
                new OpLabel(60f, 510f, inGameTranslator.Translate("Backgound Climbing Key Bind"), false),
                new OpKeyBinder(this.cfgAirJumpKey,new Vector2(300f,510f),new Vector2(100f,30f),false,OpKeyBinder.BindController.AnyController),
               
            };

            //将定义完毕的UI部件组添加至子页面中
            opTab.AddItems(myUI1);
            opTab1.AddItems(myUI2);

        }

    }
}
