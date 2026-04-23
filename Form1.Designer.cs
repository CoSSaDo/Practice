namespace Practice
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            button7 = new Button();
            pictureBox2 = new PictureBox();
            button4 = new Button();
            label1 = new Label();
            button5 = new Button();
            button6 = new Button();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            button8 = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            SuspendLayout();
            // 
            // button1
            // 
            button1.BackColor = Color.LightSlateGray;
            button1.Font = new Font("Calibri", 12F);
            button1.ForeColor = Color.White;
            button1.Location = new Point(14, 664);
            button1.Name = "button1";
            button1.Size = new Size(295, 100);
            button1.TabIndex = 1;
            button1.Text = "Нахождение корня\r\nМетодом Половинного Деления";
            button1.UseCompatibleTextRendering = true;
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            button1.MouseEnter += Button_MouseEnter;
            // 
            // button2
            // 
            button2.BackColor = Color.LightSlateGray;
            button2.Font = new Font("Calibri", 12F);
            button2.ForeColor = Color.White;
            button2.Location = new Point(315, 664);
            button2.Name = "button2";
            button2.Size = new Size(295, 100);
            button2.TabIndex = 2;
            button2.Text = "Нахождение корня\r\nМетодом Хорд";
            button2.UseCompatibleTextRendering = true;
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            button2.MouseEnter += Button_MouseEnter;
            // 
            // button3
            // 
            button3.BackColor = Color.LightSlateGray;
            button3.Font = new Font("Calibri", 12F);
            button3.ForeColor = Color.White;
            button3.Location = new Point(610, 664);
            button3.Name = "button3";
            button3.Size = new Size(295, 100);
            button3.TabIndex = 3;
            button3.Text = "Нахождение корня\r\nМетодом Ньютона (касательных)";
            button3.UseCompatibleTextRendering = true;
            button3.UseVisualStyleBackColor = false;
            button3.Click += button3_Click;
            button3.MouseEnter += Button_MouseEnter;
            // 
            // button7
            // 
            button7.BackColor = Color.LightSlateGray;
            button7.Font = new Font("Calibri", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            button7.ForeColor = Color.White;
            button7.Location = new Point(610, 769);
            button7.Name = "button7";
            button7.Size = new Size(295, 39);
            button7.TabIndex = 7;
            button7.Text = "Выход";
            button7.UseCompatibleTextRendering = true;
            button7.UseVisualStyleBackColor = false;
            button7.Click += button7_Click;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = Properties.Resources.Рисунок1;
            pictureBox2.Location = new Point(173, 319);
            pictureBox2.Margin = new Padding(3, 4, 3, 4);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(538, 339);
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.TabIndex = 10;
            pictureBox2.TabStop = false;
            pictureBox2.Click += pictureBox2_Click;
            // 
            // button4
            // 
            button4.BackColor = Color.LightSlateGray;
            button4.Font = new Font("Calibri", 12F);
            button4.ForeColor = Color.White;
            button4.Location = new Point(14, 89);
            button4.Margin = new Padding(3, 4, 3, 4);
            button4.Name = "button4";
            button4.Size = new Size(295, 100);
            button4.TabIndex = 11;
            button4.Text = "Метод Половинного Деления";
            button4.UseVisualStyleBackColor = false;
            button4.Click += button4_Click_1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Calibri", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label1.Location = new Point(285, 12);
            label1.Name = "label1";
            label1.Size = new Size(390, 33);
            label1.TabIndex = 14;
            label1.Text = "Методы нахождения корней F(x)";
            // 
            // button5
            // 
            button5.BackColor = Color.LightSlateGray;
            button5.Font = new Font("Calibri", 12F);
            button5.ForeColor = Color.White;
            button5.Location = new Point(315, 89);
            button5.Margin = new Padding(3, 4, 3, 4);
            button5.Name = "button5";
            button5.Size = new Size(295, 100);
            button5.TabIndex = 15;
            button5.Text = "Метод хорд";
            button5.UseVisualStyleBackColor = false;
            button5.Click += button5_Click_1;
            // 
            // button6
            // 
            button6.BackColor = Color.LightSlateGray;
            button6.Font = new Font("Calibri", 12F);
            button6.ForeColor = Color.White;
            button6.Location = new Point(610, 89);
            button6.Margin = new Padding(3, 4, 3, 4);
            button6.Name = "button6";
            button6.Size = new Size(295, 100);
            button6.TabIndex = 16;
            button6.Text = "Метод Ньютона (касательных)";
            button6.UseVisualStyleBackColor = false;
            button6.Click += button6_Click;
            // 
            // label3
            // 
            label3.BackColor = Color.AliceBlue;
            label3.Font = new Font("Calibri", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label3.Location = new Point(25, 193);
            label3.Name = "label3";
            label3.Size = new Size(880, 100);
            label3.TabIndex = 17;
            label3.Text = "Берётся интервал [a,b],где функция меняет знак.На каждом шаге: делим интервал пополам,затемвыбираем ту половину, где знак функции меняется.Постепенно сужаем интервал до корня.";
            label3.Click += label3_Click_2;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Calibri", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label4.Location = new Point(25, 51);
            label4.Name = "label4";
            label4.Size = new Size(207, 33);
            label4.TabIndex = 18;
            label4.Text = "Принцип метода\r\n";
            // 
            // label5
            // 
            label5.BackColor = Color.AliceBlue;
            label5.Font = new Font("Calibri", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label5.Location = new Point(25, 193);
            label5.Name = "label5";
            label5.Size = new Size(880, 121);
            label5.TabIndex = 19;
            label5.Text = "Через две точки графика функции проводится прямая (хорда), и точка её пересечения с осью x берётся как новое приближение корня";
            label5.Click += label5_Click;
            // 
            // button8
            // 
            button8.BackColor = Color.LightSlateGray;
            button8.Font = new Font("Calibri", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            button8.ForeColor = Color.White;
            button8.Location = new Point(14, 770);
            button8.Name = "button8";
            button8.Size = new Size(295, 39);
            button8.TabIndex = 20;
            button8.Text = "Сведения о программе";
            button8.UseCompatibleTextRendering = true;
            button8.UseVisualStyleBackColor = false;
            button8.Click += button8_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(919, 813);
            Controls.Add(button8);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(button6);
            Controls.Add(button5);
            Controls.Add(label1);
            Controls.Add(button4);
            Controls.Add(pictureBox2);
            Controls.Add(button7);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(button1);
            ForeColor = Color.Black;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            Name = "Form1";
            Text = "Find X";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Button button1;
        private Button button2;
        private Button button3;
        private Button button7;
        private PictureBox pictureBox2;
        private Button button4;
        private Label label1;
        private Button button5;
        private Button button6;
        private Label label3;
        private Label label4;
        private Label label5;
        private Button button8;
    }
}
