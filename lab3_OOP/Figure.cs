using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab3_OOP
{
    public abstract class Figure
    {
        protected int x;
        protected int y;

        public Figure(int x, int y)
        {
            this.x = x;
            this.y = y;
        }

        public int X
        {
            get { return x; }
            set { x = value; }
        }

        public int Y
        {
            get { return y; }
            set { y = value; }
        }


        public abstract void DrawBlack(Graphics g);
        public abstract void HideDrawingBackGround(Graphics g, Color backColor);

        public void MoveRight(Graphics g, Color backColor, int distance)
        {
            for (int i = 0; i < distance; i++)
            {
                DrawBlack(g);
                Thread.Sleep(50);
                HideDrawingBackGround(g, backColor);
                x += 3;
            }
            DrawBlack(g);
        }

        
    }
}
