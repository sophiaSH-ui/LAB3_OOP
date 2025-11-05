namespace lab3_OOP
{
    public partial class Form1 : Form
    {

        public Form1()
        {
            InitializeComponent();
        }


        private void Circle_Click(object sender, EventArgs e)
        {
            Hide();
            Form2 circle = new Form2();
            circle.ShowDialog();
            Close();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            this.Text = "Lab 3 Ч Figures Menu";
            label1.Text = "¬ибер≥ть ф≥гуру:";
        }

        private void Square_Click(object sender, EventArgs e)
        {
            Hide();
            Form3 square = new Form3();
            square.ShowDialog();
            Close();

        }

        private void Rhomb_Click(object sender, EventArgs e)
        {
            Hide();
            Form4 square = new Form4();
            square.ShowDialog();
            Close();


        }
    }
}
