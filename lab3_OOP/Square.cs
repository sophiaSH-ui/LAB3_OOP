using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab3_OOP
{
    public class Square : Figure
    {
        private int side;

        public Square(int x, int y, int side) : base(x, y)
        {
            this.side = side;
        }

        public override void DrawBlack(Graphics g)
        {
            g.DrawRectangle(Pens.Black, x - side / 2, y - side / 2, side, side);
        }

        public override void HideDrawingBackGround(Graphics g, Color backColor)
        {
            using (Pen pen = new Pen(backColor))
                g.DrawRectangle(pen, x - side / 2, y - side / 2, side, side);
        }
    }
}
