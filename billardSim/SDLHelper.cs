using System;
using System.Collections.Generic;
using System.Net.Security;
using System.Text;

namespace billardSim;

unsafe static class SDLHelper
{
    public static void InitWindow(out Sdl sdl, out Window* window, out Renderer* renderer, int width, int height, string name)
    {
        sdl = Sdl.GetApi();

        sdl.Init(Sdl.InitVideo);

        window = sdl.CreateWindow(name, 100, 100, width, height, (uint)WindowFlags.Shown);

        renderer = sdl.CreateRenderer(window, -1, (uint)RendererFlags.Accelerated);
    }
    public static void RenderBalls(Sdl sdl, Renderer* renderer, Ball[] balls)
    {
        foreach (Ball ball in balls)
        {

            for (int y = -ball.radius; y <= ball.radius; y++)
            {
                int x = (int)Math.Sqrt(ball.radius * ball.radius - y * y);

                sdl.SetRenderDrawColor(renderer, ball.ballCol.R, ball.ballCol.G, ball.ballCol.B, ball.ballCol.A);
                sdl.RenderDrawLine(renderer, (int)ball.x - x, (int)ball.y + y, (int)ball.x + x, (int)ball.y + y);
            }
        }
    }
    public static void updateWindow(Sdl sdl, Renderer* renderer, Color color)
    {
        sdl.SetRenderDrawColor(renderer, color.R, color.G, color.B, color.A);
        sdl.RenderClear(renderer);
    }
    public static void RenderWindow(Sdl sdl, Renderer* renderer)
    {
        sdl.RenderPresent(renderer);
    }

    public static void cleanUpWindow(Sdl sdl, Renderer* renderer, Window* window)
    {
        sdl.DestroyRenderer(renderer);
        sdl.DestroyWindow(window);
        sdl.Quit();
    }

    public static void HandleEvents(Sdl sdl, ref bool running, ref bool LBDown)
    {
        Event e;
        while (sdl.PollEvent(&e) != 0)
        {
            if (e.Type == (uint)EventType.Quit)
            {
                running = false;
            }

            if (e.Type == (uint)EventType.Keydown)
            {
                switch (e.Key.Keysym.Sym)
                {
                    case (int)KeyCode.KSpace:
                        break;
                }
            }

            if (e.Type == (uint)EventType.Keyup)
            {
                switch (e.Key.Keysym.Sym)
                {
                    case (int)KeyCode.KSpace:
                        break;
                }
            }

            if (e.Type == (uint)EventType.Mousebuttondown)
            {
                switch (e.Button.Button)
                {
                    case Sdl.ButtonLeft:
                        LBDown = true;
                        break;
                }
            }

            if (e.Type == (uint)EventType.Mousebuttonup)
            {
                switch (e.Button.Button)
                {
                    case Sdl.ButtonLeft:
                        LBDown = false;
                        break;
                }
            }
        }
    }
}
