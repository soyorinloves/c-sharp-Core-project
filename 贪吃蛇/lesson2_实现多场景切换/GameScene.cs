using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using 贪吃蛇.lesson1_Game对象和场景更新接口;
using 贪吃蛇.lesson4_继承游戏对象基类的对象;
using 贪吃蛇.lesson5_地图对象;
using 贪吃蛇.lesson6_蛇对象;

namespace 贪吃蛇.lesson2_实现多场景切换
{
    internal class GameScene : ISceneUpdate
    {
        Map map;
        Snake snake;
        Food food;
        int updateIndex = 0;
            
        public GameScene()
        {
            map = new Map();
            snake = new Snake(40,10);
            food = new Food(snake);
        }
        public void Update()
        {
            if (updateIndex % 5000 == 0)
            {
                map.Draw();

                food.Draw();

                snake.Move();

                snake.Draw();

                if (snake.CheckEnd(map))
                {
                    Game.ChangeScene(E_SceneType.End);
                }

                snake.CheckEatFood(food);

                updateIndex = 0;
            }
            ++updateIndex;
            if (Console.KeyAvailable)
            {
                switch (Console.ReadKey(true).Key)
                {
                    case ConsoleKey.W:
                        snake.ChangeDirection(E_MoveDirection.Up);
                        break;
                    case ConsoleKey.S:
                        snake.ChangeDirection(E_MoveDirection.Down);
                        break;
                    case ConsoleKey.A:
                        snake.ChangeDirection(E_MoveDirection.Left);
                        break;
                    case ConsoleKey.D:
                        snake.ChangeDirection(E_MoveDirection.Right);
                        break;
                }
            }
        }
    }
}
