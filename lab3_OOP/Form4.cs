using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace lab3_OOP
{
    public partial class Form4 : Form
    {
        private Rhomb r;
        private Button moveBtn;

        public Form4()
        {
            InitializeComponent();
            this.DoubleBuffered = true;
            r = new Rhomb(400, 200, 100, 155);

            this.Paint += Form4_Paint;

            moveBtn = new Button
            {
                Text = "Move Down",
                AutoSize = true,
                Location = new Point(10, 10)
            };
            moveBtn.Click += moveBtn_Click;

            this.Controls.Add(moveBtn);
        }

        private void Form4_Paint(object sender, PaintEventArgs e)
        {
            r.DrawBlack(e.Graphics);
        }

        private void moveBtn_Click(object sender, EventArgs e)
        {
            using (Graphics g = this.CreateGraphics())
            {
                for (int i = 0; i < 30; i++)
                {
                    r.DrawBlack(g);
                    System.Threading.Thread.Sleep(50);
                    r.HideDrawingBackGround(g, this.BackColor);
                    r.Y += 3; // рух вниз на 3 пікселі
                }
                r.DrawBlack(g);
            }

            this.Invalidate();
        }

        //private void timer1_Tick(object sender, EventArgs e)
        //{

        //}

        private void button1_Click(object sender, EventArgs e)
        {
            Hide();
            Form1 mainForm = new Form1();
            mainForm.ShowDialog();
            this.Close();

        }
    }
}
