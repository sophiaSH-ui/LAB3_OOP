using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab3_OOP
{
    public class Circle : Figure
    {
        private int radius;

        public Circle(int x, int y, int radius) : base(x, y)
        {
            this.radius = radius;
        }

        public override void DrawBlack(Graphics g)
        {
            g.DrawEllipse(Pens.Black, x - radius, y - radius, 2 * radius, 2 * radius);
        }

        public override void HideDrawingBackGround(Graphics g, Color backColor)
        {
            using (Pen pen = new Pen(backColor))
                g.DrawEllipse(pen, x - radius, y - radius, 2 * radius, 2 * radius);
        }
    }
}
