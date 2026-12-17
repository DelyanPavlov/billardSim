using System;
using System.Collections.Generic;
using System.Text;

namespace billardSim;

internal class Ball
{
    public float x, y;
    public float velocity;
    public int radius;
    public Color ballCol;
    public Vector2 dir = new Vector2(0, 0);
    public bool updated;

    public Ball(float x, float y, int radius, Color ballCol)
    {
        this.x = x;
        this.y = y;
        this.radius = radius;
        this.ballCol = ballCol;
    }
    public List<Ball> CalcCollision(Ball[] balls, Ball currBall)
    {
        List<Ball> outList = new List<Ball>();
        for (int i = 0; i < balls.Length; i++)
        {
            if (balls[i] != currBall)
            {
                float distance = distanceFromBall((int)balls[i].x, (int)balls[i].y, (int)x, (int)y);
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
        if (y <= radius || y >= windowH - radius)
        {
            dir.Y *= -1;
            velocity = MathF.Max(velocity - 0.5f, 0f); ;
        }
        if (x <= radius || x >= windowW - radius)
        {
            dir.X *= -1;
            velocity = MathF.Max(velocity - 0.5f, 0f);
        }
    }

    public static float distanceFromBall(int X1, int Y1, int X2, int Y2)
    {
        return MathF.Sqrt((X1 - X2) * (X1 - X2) + (Y1 - Y2) * (Y1 - Y2));
    }

    public void MoveBall()
    {
        Vector2 newBallPos = new Vector2(x, y) + dir * velocity * 0.05f;
        velocity = MathF.Max(velocity - (Program.ballSlowDown * MathF.Sqrt(velocity)), 0f);
        x = newBallPos.X;
        y = newBallPos.Y;
    }
}
