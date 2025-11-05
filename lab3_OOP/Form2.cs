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
    public partial class Form2 : Form
    {
        private Circle c;
        private Button moveBtn;

        public Form2()
        {
            InitializeComponent();
            this.DoubleBuffered = true;

            c = new Circle(400, 200, 50);

            this.Paint += Form2_Paint;

            moveBtn = new Button
            {
                Text = "Move Right",
                AutoSize = true,
                Location = new Point(10, 10)
            };

            moveBtn.Click += moveBtn_Click;
            this.Controls.Add(moveBtn);
        }

        private void Form2_Paint(object sender, PaintEventArgs e)
        {
            c.DrawBlack(e.Graphics);
        }

        private void moveBtn_Click(object sender, EventArgs e)
        {

            c.MoveRight(this.CreateGraphics(), this.BackColor, 30);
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
