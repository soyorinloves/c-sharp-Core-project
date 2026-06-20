using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using 贪吃蛇.lesson3继承游戏对象基类的对象;

namespace 贪吃蛇.lesson4_继承游戏对象基类的对象
{
    enum E_SnakeBodyType
    {
        Head,
        Body,
    }

    internal class SnakeBody : GameObject
    {
        private E_SnakeBodyType type;
        public SnakeBody(int x, int y, E_SnakeBodyType type)
        {
            this.type = type;
            this.pos = new Position(x, y);
        }
        public override void Draw()
        {
            Console.SetCursorPosition(pos.x, pos.y);
            Console.ForegroundColor = type == E_SnakeBodyType.Head ? ConsoleColor.Yellow : ConsoleColor.Green;
            Console.Write(type == E_SnakeBodyType.Head ? "●" : "○");
        }
    }
}
