using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace billardSim;

unsafe static internal class Program
{
    public static readonly float maxForce = 2;
    public static readonly float ballSlowDown = 0.01f;
    static void Main(string[] args)
    {
        bool running = true;
        bool LBDown = false;
        int activeBall = -1;
        int windowW = 396, windowH = 792;
        int mouseX, mouseY;
        Sdl sdl;
        Window* window;
        Renderer* renderer;
        Stopwatch runtime = new Stopwatch();
        SDLHelper.InitWindow(out sdl, out window, out renderer, windowW, windowH, "Billard Sim");

        Ball[] balls = {
            new Ball(100, 100, 10, new Color(255, 0, 0, 255)),
            new Ball(200, 100, 10, new Color(0, 255, 0, 255)),
            new Ball(100, 200, 10, new Color(0, 0, 255, 255))
        };

        while (running)
        {
            for (int j = 0; j < balls.Length; j++)
            {
                balls[j].updated = false;
            }
            runtime.Restart();

            SDLHelper.updateWindow(sdl, renderer, new Color(30, 30, 30, 255));

            SDLHelper.HandleEvents(sdl, ref running, ref LBDown);

            sdl.GetMouseState(&mouseX, &mouseY);

            if (!LBDown && activeBall >= 0)
            {
                balls[activeBall].dir = Vector2.Normalize(new Vector2(balls[activeBall].x, balls[activeBall].y) - new Vector2(mouseX, mouseY));
                balls[activeBall].velocity = MathF.Max(MathF.Abs((new Vector2(balls[activeBall].x, balls[activeBall].y) - new Vector2(mouseX, mouseY)).Length() * 0.2f), maxForce);
            }

            foreach (Ball b in balls)
            {
                b.MoveBall();
                b.lineBall(windowW, windowH);
            }

            for (int j = 0; j < balls.Length; j++)
            {
                List<Ball> ballsHit = balls[j].CalcCollision(balls, balls[j]);
                foreach (Ball b in ballsHit)
                {
                    if (!b.updated && !balls[j].updated)
                    {
                        b.dir = Vector2.Normalize(balls[j].dir - b.dir);
                        b.velocity = balls[j].velocity;
                        b.updated = true;
                        balls[j].updated = true;
                    }
                }
            }

            SDLHelper.RenderBalls(sdl, renderer, balls);

            if (!LBDown) activeBall = -1;
            for (int i = 0; i < balls.Length; i++)
            {
                if ((Ball.distanceFromBall(mouseX, mouseY, (int)balls[i].x, (int)balls[i].y) < balls[i].radius || activeBall == i) && LBDown)
                {
                    activeBall = i;
                    sdl.SetRenderDrawColor(renderer, 255, 255, 255, 255);
                    sdl.RenderDrawLine(renderer, (int)balls[i].x, (int)balls[i].y, mouseX, mouseY);

                    break;
                }
            }


            SDLHelper.RenderWindow(sdl, renderer);

            Console.Clear();
            Console.WriteLine(runtime.ElapsedMilliseconds + "ms");
        }

        SDLHelper.cleanUpWindow(sdl, renderer, window);
    }
}
