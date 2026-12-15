using System;
using System.Collections.Generic;
using System.Net.Security;
using System.Text;

namespace billardSim;

unsafe static class Render
{
    public static void InitWindow(out Sdl sdl, out Window* window, out Renderer* renderer)
    {
        sdl = Sdl.GetApi();

        sdl.Init(Sdl.InitVideo);

        window = sdl.CreateWindow("Billard Sim", 100, 100, 800, 600, (uint)WindowFlags.Shown);

        renderer = sdl.CreateRenderer(window, -1, (uint)RendererFlags.Accelerated);
    }
    public static void RenderBalls(Sdl sdl, Renderer* renderer, Ball[] balls)
    {
        foreach (Ball ball in balls)
        {
            sdl.SetRenderDrawColor(renderer, ball.ballCol.R, ball.ballCol.G, ball.ballCol.B, ball.ballCol.A);

            for (int y = -ball.radius; y <= ball.radius; y++)
            {
                int x = (int)Math.Sqrt(ball.radius * ball.radius - y * y);

                sdl.RenderDrawLine(renderer, ball.x - x, ball.y + y, ball.x + x, ball.y + y);
            }
        }
    }

    public static List<Event> HandleEvents(Sdl sdl)
    {
        List<Event> events = new List<Event>();
        Event e;

        while (sdl.PollEvent(&e) != 0)
        {
            events.Add(e);
        }

        return events;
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
}
