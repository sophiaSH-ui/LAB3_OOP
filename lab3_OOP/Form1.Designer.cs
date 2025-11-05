namespace lab3_OOP
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            Circle = new Button();
            Square = new Button();
            Rhomb = new Button();
            label1 = new Label();
            SuspendLayout();
            // 
            // Circle
            // 
            Circle.Location = new Point(349, 90);
            Circle.Name = "Circle";
            Circle.Size = new Size(75, 23);
            Circle.TabIndex = 0;
            Circle.Text = "Circle";
            Circle.UseVisualStyleBackColor = true;
            Circle.Click += Circle_Click;
            // 
            // Square
            // 
            Square.Location = new Point(349, 180);
            Square.Name = "Square";
            Square.Size = new Size(75, 23);
            Square.TabIndex = 1;
            Square.Text = "Square";
            Square.UseVisualStyleBackColor = true;
            Square.Click += Square_Click;
            // 
            // Rhomb
            // 
            Rhomb.Location = new Point(349, 276);
            Rhomb.Name = "Rhomb";
            Rhomb.Size = new Size(75, 23);
            Rhomb.TabIndex = 2;
            Rhomb.Text = "Rhomb";
            Rhomb.UseVisualStyleBackColor = true;
            Rhomb.Click += Rhomb_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(339, 35);
            label1.Name = "label1";
            label1.Size = new Size(38, 15);
            label1.TabIndex = 3;
            label1.Text = "label1";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label1);
            Controls.Add(Rhomb);
            Controls.Add(Square);
            Controls.Add(Circle);
            Name = "Form1";
            Text = "MyProg";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button Circle;
        private Button Square;
        private Button Rhomb;
        private Label label1;
    }
}
