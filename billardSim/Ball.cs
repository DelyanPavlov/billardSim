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

        public Ball(int x, int y, int radius, Color ballCol)
        {
            this.x = x;
            this.y = y;
            this.ballCol = ballCol;
            this.radius = radius;
        }
    }
}
