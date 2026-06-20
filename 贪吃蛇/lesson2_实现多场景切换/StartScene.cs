using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using 贪吃蛇.lesson1_Game对象和场景更新接口;

namespace 贪吃蛇.lesson2_实现多场景切换
{
    class StartScene : StartOrEndBaseScene
    {
        public StartScene()
        {
            strTitle = "贪吃蛇";
            strOne = "开始游戏";
        }

        public override void EnterJ()
        {
            if (nowSceneIndex == 0)
            {
                Game.ChangeScene(E_SceneType.Game); 
            }
            else
            {
                Environment.Exit(0);
            }
        }
    }
}
