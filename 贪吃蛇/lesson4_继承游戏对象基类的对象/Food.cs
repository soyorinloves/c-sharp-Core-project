
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using 贪吃蛇.lesson1_Game对象和场景更新接口;
using 贪吃蛇.lesson3继承游戏对象基类的对象;
using 贪吃蛇.lesson6_蛇对象;

namespace 贪吃蛇.lesson4_继承游戏对象基类的对象
{
    class Food : GameObject 
    {
        public Food(Snake snake)
        {
            Reposition(snake);
        }
        public override void Draw()
        {
            Console.SetCursorPosition(pos.x, pos.y);
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.Write("○");
        }
        public void Reposition(Snake snake)
        {
            Random random = new Random();
            int x = random.Next(2, Game.w / 2 - 1) * 2;
            int y = random.Next(1, Game.h - 4);
            pos = new Position(x, y);
            if (snake.CheckEat(pos))
            {
                Reposition(snake);
            }
        }
    }
}
