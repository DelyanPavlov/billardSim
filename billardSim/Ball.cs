using System;
using System.Collections.Generic;
using System.Text;

namespace billardSim;

internal class Ball
{
    public int x, y;
    public int radius;
    public Color ballCol;
    public Vector2 velocity = new Vector2(0, 0);

    public Ball(int x, int y, int radius, Color ballCol)
    {
        this.x = x;
        this.y = y;
        this.ballCol = ballCol;
        this.radius = radius;
    }
    public List<Ball> CalcCollision(Ball[] balls, Ball currBall)
    {
        List<Ball> outList = new List<Ball>();
        for (int i = 0; i < balls.Length; i++)
        {
            if (balls[i] != currBall)
            {
                float distance = distanceFromBall(balls[i].x, balls[i].y, x, y);
                if (distance <= radius + balls[i].radius)
                {
                    outList.Add(balls[i]);
                }
            }
        }
        return outList;
    }

    public void lineBall(int windowW, int windowH)
    {
        if(y <= radius || y >= windowH - radius)
        {
            velocity.Y *= -1;
        }
        if (x <= radius || x >= windowW - radius)
        {
            velocity.X *= -1;
        }
    }

    public static float distanceFromBall(int X1, int Y1, int X2, int Y2)
    {
        return MathF.Sqrt((X1 - X2) * (X1 - X2) + (Y1 - Y2) * (Y1 - Y2));
    }
}
