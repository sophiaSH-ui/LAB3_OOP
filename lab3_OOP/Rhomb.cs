using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab3_OOP
{
    public class Rhomb : Figure
    {
        private int diag1, diad2;

        public Rhomb(int x, int y, int d1, int d2) : base(x, y)
        {
            diag1 = d1;
            diad2 = d2;
        }

        public override void DrawBlack(Graphics g)
        {
            Point[] pts = {
                new Point(x, y - diad2/2),
                new Point(x + diag1/2, y),
                new Point(x, y + diad2/2),
                new Point(x - diag1/2, y)
            };
            g.DrawPolygon(Pens.Black, pts);
        }

        public override void HideDrawingBackGround(Graphics g, Color backColor)
        {
            using (Pen pen = new Pen(backColor))
            {
                Point[] pts = {
                    new Point(x, y - diad2/2),
                    new Point(x + diag1/2, y),
                    new Point(x, y + diad2/2),
                    new Point(x - diag1/2, y)
                };
                g.DrawPolygon(pen, pts);
            }
        }
    }
}
