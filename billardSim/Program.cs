using System.Diagnostics;

namespace billardSim;

unsafe internal class Program
{
    static void Main(string[] args)
    {
        bool running = true;
        int mouseX, mouseY;
        Sdl sdl;
        Window* window;
        Renderer* renderer;
        Stopwatch runtime = new Stopwatch();

        Render.InitWindow(out sdl, out window, out renderer);

        Ball[] balls = new Ball[] {
            new Ball(100, 100, 10, new Color(255, 0, 0, 0)),
            new Ball(100, 160, 10, new Color(255, 0, 0, 0)),
            new Ball(160, 100, 10, new Color(255, 0, 0, 0)),
            new Ball(160, 160, 10, new Color(255, 0, 0, 0)),
            new Ball(100, 200, 10, new Color(255, 0, 0, 0)),
            new Ball(200, 100, 10, new Color(255, 0, 0, 0)),
            new Ball(10, 10, 20, new Color(0, 0, 255, 0))
        };

        bool spaceHeld = false;

        while (running)
        {
            runtime.Restart();

            Render.updateWindow(sdl, renderer, new Color(30, 30, 30, 255));

            foreach (Event e in Render.HandleEvents(sdl))
            {
                if (e.Type == (uint)EventType.Quit)
                    running = false;

                if (e.Type == (uint)EventType.Keydown)
                {
                    switch (e.Key.Keysym.Sym)
                    {
                        case (int)KeyCode.KSpace:
                            spaceHeld = true;
                            break;
                    }
                }

                if (e.Type == (uint)EventType.Keyup)
                {
                    switch (e.Key.Keysym.Sym)
                    {
                        case (int)KeyCode.KSpace:
                            spaceHeld = false;
                            break;
                    }
                }

                balls[0].ballCol = spaceHeld ? new Color(0, 255, 0, 255) : new Color(255, 0, 0, 255);
            }

            sdl.GetMouseState(&mouseX, &mouseY);

            balls.Last<Ball>().x = mouseX;
            balls.Last<Ball>().y = mouseY;

            List<int> ballsHit = balls.Last<Ball>().CalcColision(balls, balls.Length - 1);

            if (ballsHit.Count != 0)
            {
                for (int i = 0; i < balls.Length; i++)
                {
                    if (ballsHit.Contains(i))
                    {
                        balls[balls.Length - 1].ballCol = new Color(255, 255, 255, 255);
                        balls[i].hit = true;
                    }
                    else
                    {
                        balls[balls.Length - 1].ballCol = new Color(255, 0, 0, 255);
                        balls[i].hit = false;
                    }
                }
            }

            for (int i = 0; i < balls.Length; i++)
            {
                balls[i].ballCol = balls[i].hit ? new Color(255, 255, 255, 255) : new Color(255, 0, 0, 255);
            }
            Render.RenderBalls(sdl, renderer, balls);
            Render.RenderWindow(sdl, renderer);
            Console.Clear();
            Console.WriteLine(runtime.ElapsedMilliseconds + "ms");
        }

        Render.cleanUpWindow(sdl, renderer, window);
    }
}
