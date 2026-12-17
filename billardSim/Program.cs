using System.Diagnostics;

namespace billardSim;

unsafe internal class Program
{
    static void Main(string[] args)
    {
        bool running = true;
        bool LBDown = false;
        int activeBall = -1; 
        int mouseX, mouseY;
        Sdl sdl;
        Window* window;
        Renderer* renderer;
        Stopwatch runtime = new Stopwatch();
        SDLHelper.InitWindow(out sdl, out window, out renderer, 800, 600, "Billard Sim");

        Ball[] balls = {
            new Ball(100, 100, 10, new Color(255, 0, 0, 0))
        };

        while (running)
        {
            runtime.Restart();

            SDLHelper.updateWindow(sdl, renderer, new Color(30, 30, 30, 255));

            SDLHelper.HandleEvents(sdl, ref running, ref LBDown);

            sdl.GetMouseState(&mouseX, &mouseY);

            if (!LBDown) activeBall = -1;
            for (int i = 0; i < balls.Length; i++)
            {
                balls[i].ballCol = new Color(255, 0, 0, 255);
                if ((Ball.distanceFromBall(mouseX, mouseY, balls[i].x, balls[i].y) < balls[i].radius || activeBall == i) && LBDown)
                {
                    activeBall = i;
                    sdl.SetRenderDrawColor(renderer, 255, 255, 255, 255);
                    sdl.RenderDrawLine(renderer, balls[i].x, balls[i].y, mouseX, mouseY);

                    break;
                }
            }

            for (int j = 0; j < balls.Length; j++)
            {
                List<Ball> ballsHit = balls[j].CalcCollision(balls, balls[j]);
                foreach (Ball b in ballsHit)
                {
                    b.ballCol = new Color(255, 255, 255, 255);
                }
            }

            SDLHelper.RenderBalls(sdl, renderer, balls);
            SDLHelper.RenderWindow(sdl, renderer);

            Console.Clear();
            Console.WriteLine(runtime.ElapsedMilliseconds + "ms");
        }

        SDLHelper.cleanUpWindow(sdl, renderer, window);
    }
}
