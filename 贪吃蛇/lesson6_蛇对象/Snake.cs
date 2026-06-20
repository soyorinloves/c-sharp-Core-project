using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using 贪吃蛇.lesson1_Game对象和场景更新接口;
using 贪吃蛇.lesson3继承游戏对象基类的对象;
using 贪吃蛇.lesson4_继承游戏对象基类的对象;
using 贪吃蛇.lesson5_地图对象;

namespace 贪吃蛇.lesson6_蛇对象
{
    enum E_MoveDirection
    {
        Up,
        Down,
        Left,
        Right
    }
    class Snake : IDraw
    {
        SnakeBody[] bodys;
        int nowBodyCount;
        E_MoveDirection moveDirection;
        public Snake(int x , int y)
        {
            bodys = new SnakeBody[500];
            bodys[0] = new SnakeBody(x, y, E_SnakeBodyType.Head);
            nowBodyCount = 1;

            moveDirection = E_MoveDirection.Right;
        }

        public void Draw()
        {
            for (int i = 0; i < nowBodyCount; i++)
            {
                bodys[i].Draw();
            }
        }

        public void Move()
        {
            SnakeBody lastbody = bodys[nowBodyCount - 1];
            Console.SetCursorPosition(lastbody.pos.x, lastbody.pos.y);
            Console.Write("  ");

            for (int i = nowBodyCount - 1; i > 0; i--)
            {
                bodys[i].pos = bodys[i - 1].pos;
            }
            
            switch (moveDirection)
            {
                case E_MoveDirection.Up:
                    bodys[0].pos.y--;
                    break;
                case E_MoveDirection.Down:
                    bodys[0].pos.y++;
                    break;
                case E_MoveDirection.Left:
                    bodys[0].pos.x-=2;
                    break;
                case E_MoveDirection.Right:
                    bodys[0].pos.x+=2;
                    break;
            }
        }

        public void ChangeDirection(E_MoveDirection newDirection)
        {
            if(newDirection == moveDirection || (newDirection == E_MoveDirection.Up && moveDirection == E_MoveDirection.Down)
                || (newDirection == E_MoveDirection.Down && moveDirection == E_MoveDirection.Up)
                || (newDirection == E_MoveDirection.Left && moveDirection == E_MoveDirection.Right)
                || (newDirection == E_MoveDirection.Right && moveDirection == E_MoveDirection.Left)) 
            {
                return;
            }
            moveDirection = newDirection;
        }

        public bool CheckEnd(Map map)
        {
            for (int i = 0; i < map.walls.Length; i++)
            {
                if(bodys[0].pos == map.walls[i].pos)
                {
                    return true;
                }
            }
            for (int i = 1; i < nowBodyCount; i++)
            {
                if (bodys[0].pos == bodys[i].pos)
                {
                    return true;
                }
            }
            return false;
        }

        public bool CheckEat(Position p)
        {
            for (int i = 0; i < nowBodyCount; i++)
            {
                if (bodys[i].pos == p)
                {
                    return true;
                }
            }
            return false;
        }
        public void CheckEatFood(Food food)
        {
            if(bodys[0].pos == food.pos)
            {
                food.Reposition(this);

                AddBody();
            }
        }
        public void AddBody()
        {
            SnakeBody lastbody = bodys[nowBodyCount - 1];
            bodys[nowBodyCount] = new SnakeBody(lastbody.pos.x, lastbody.pos.y, E_SnakeBodyType.Body);
            ++nowBodyCount;
        }
    }
}
