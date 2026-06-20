using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using 贪吃蛇.lesson1_Game对象和场景更新接口;

namespace 贪吃蛇.lesson2_实现多场景切换
{
    class EndScene : StartOrEndBaseScene
    {
        public EndScene()
        {
            strTitle = "游戏结束";
            strOne = "重新开始";
        }
        public override void EnterJ()
        {
            if (nowSceneIndex == 0)
            {
                Game.ChangeScene(E_SceneType.Start);
            }
            else
            {
                Environment.Exit(0);
            }
        }
    }
}
