using System;
using System.Collections.Generic;
using System.Text;

namespace billardSim
{
    internal class Ball
    {
        public int x, y;
        public int radius;
        public Color ballCol;
        public bool hit;

        public Ball(int x, int y, int radius, Color ballCol)
        {
            this.x = x;
            this.y = y;
            this.ballCol = ballCol;
            this.radius = radius;
        }
        public List<int> CalcColision(Ball[] balls, int currBall)
        {
            List<int> outList = new List<int>();
            outList.Clear();
            for (int i = 0; i < balls.Length; i++)
            {
                if (i != currBall)
                {
                    float distance = MathF.Sqrt(MathF.Abs(x - balls[i].x) * MathF.Abs(x - balls[i].x) + MathF.Abs(y - balls[i].y) * MathF.Abs(y - balls[i].y));
                    if (distance <= radius + balls[i].radius)
                    {
                        outList.Add(i);
                    }
                }
            }
            return outList;
        }
    }
}
