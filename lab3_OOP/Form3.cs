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
    public partial class Form3 : Form
    {
        private Square s;
        private Button moveBtn;

        public Form3()
        {
            InitializeComponent();
            this.DoubleBuffered = true;
            s = new Square(400, 200, 85);

            this.Paint += Form3_Paint;

            moveBtn = new Button
            {
                //Text = "Move Left",
                Text = "Move Right",
                AutoSize = true,
                Location = new Point(10, 10)
            };
            moveBtn.Click += moveBtn_Click;

            this.Controls.Add(moveBtn);
        }

        private void Form3_Paint(object sender, PaintEventArgs e)
        {
            s.DrawBlack(e.Graphics);
        }

        //private void moveBtn_Click(object sender, EventArgs e)
        //{
        //    using (Graphics g = this.CreateGraphics())
        //    {
        //        for (int i = 0; i < 30; i++)
        //        {
        //            s.DrawBlack(g);
        //            System.Threading.Thread.Sleep(50);
        //            s.HideDrawingBackGround(g, this.BackColor);
        //            s.X -= 3;  // рух ліворуч на 3 пікселі
        //        }
        //        s.DrawBlack(g);
        //    }

        //    this.Invalidate();
        //}
       

        private void moveBtn_Click(object sender, EventArgs e)
        {

            s.MoveRight(this.CreateGraphics(), this.BackColor, 30);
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
