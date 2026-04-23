namespace Practice
{
    partial class Form2
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form2));
            textBox1 = new TextBox();
            label1 = new Label();
            label2 = new Label();
            textBox3 = new TextBox();
            textBox4 = new TextBox();
            chart1 = new System.Windows.Forms.DataVisualization.Charting.Chart();
            label3 = new Label();
            textBox5 = new TextBox();
            label4 = new Label();
            label5 = new Label();
            label7 = new Label();
            textBox6 = new TextBox();
            textBox7 = new TextBox();
            label8 = new Label();
            textBox8 = new TextBox();
            textBox9 = new TextBox();
            textBox10 = new TextBox();
            button1 = new Button();
            label9 = new Label();
            textBox11 = new TextBox();
            button2 = new Button();
            button3 = new Button();
            label10 = new Label();
            label11 = new Label();
            ((System.ComponentModel.ISupportInitialize)chart1).BeginInit();
            SuspendLayout();
            // 
            // textBox1
            // 
            textBox1.Location = new Point(157, 24);
            textBox1.Margin = new Padding(3, 4, 3, 4);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(262, 27);
            textBox1.TabIndex = 0;
            textBox1.TextChanged += textBox1_TextChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Calibri", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label1.Location = new Point(14, 24);
            label1.Name = "label1";
            label1.Size = new Size(144, 29);
            label1.TabIndex = 2;
            label1.Text = "Введите f (x):";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Calibri", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label2.Location = new Point(14, 75);
            label2.Name = "label2";
            label2.Size = new Size(295, 29);
            label2.TabIndex = 3;
            label2.Text = "Найти корень на отрезке от";
            label2.Click += label2_Click;
            // 
            // textBox3
            // 
            textBox3.Location = new Point(308, 75);
            textBox3.Margin = new Padding(3, 4, 3, 4);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(27, 27);
            textBox3.TabIndex = 4;
            textBox3.TextChanged += textBox3_TextChanged;
            // 
            // textBox4
            // 
            textBox4.Location = new Point(386, 75);
            textBox4.Margin = new Padding(3, 4, 3, 4);
            textBox4.Name = "textBox4";
            textBox4.Size = new Size(33, 27);
            textBox4.TabIndex = 5;
            textBox4.TextChanged += textBox4_TextChanged;
            // 
            // chart1
            // 
            chartArea1.Name = "ChartArea1";
            chart1.ChartAreas.Add(chartArea1);
            legend1.Enabled = false;
            legend1.Name = "Legend1";
            chart1.Legends.Add(legend1);
            chart1.Location = new Point(442, 24);
            chart1.Margin = new Padding(3, 4, 3, 4);
            chart1.Name = "chart1";
            series1.BorderColor = Color.Black;
            series1.ChartArea = "ChartArea1";
            series1.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Spline;
            series1.Color = Color.Blue;
            series1.Legend = "Legend1";
            series1.Name = "График f(x)";
            series1.ShadowColor = Color.FromArgb(128, 128, 255);
            chart1.Series.Add(series1);
            chart1.Size = new Size(520, 463);
            chart1.TabIndex = 6;
            chart1.Text = "chart1";
            chart1.Click += chart1_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Calibri", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label3.Location = new Point(14, 123);
            label3.Name = "label3";
            label3.Size = new Size(174, 29);
            label3.TabIndex = 7;
            label3.Text = "С точностью до:";
            label3.Click += label3_Click;
            // 
            // textBox5
            // 
            textBox5.Location = new Point(181, 127);
            textBox5.Margin = new Padding(3, 4, 3, 4);
            textBox5.Name = "textBox5";
            textBox5.Size = new Size(238, 27);
            textBox5.TabIndex = 8;
            textBox5.TextChanged += textBox5_TextChanged;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Calibri", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label4.Location = new Point(14, 168);
            label4.Name = "label4";
            label4.Size = new Size(68, 29);
            label4.TabIndex = 9;
            label4.Text = "X min";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Calibri", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label5.Location = new Point(14, 212);
            label5.Name = "label5";
            label5.Size = new Size(71, 29);
            label5.TabIndex = 10;
            label5.Text = "X max";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Calibri", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label7.Location = new Point(157, 168);
            label7.Name = "label7";
            label7.Size = new Size(68, 29);
            label7.TabIndex = 11;
            label7.Text = "Y min";
            // 
            // textBox6
            // 
            textBox6.Location = new Point(81, 168);
            textBox6.Margin = new Padding(3, 4, 3, 4);
            textBox6.Name = "textBox6";
            textBox6.Size = new Size(37, 27);
            textBox6.TabIndex = 13;
            textBox6.TextChanged += textBox6_TextChanged;
            // 
            // textBox7
            // 
            textBox7.Location = new Point(81, 212);
            textBox7.Margin = new Padding(3, 4, 3, 4);
            textBox7.Name = "textBox7";
            textBox7.Size = new Size(37, 27);
            textBox7.TabIndex = 14;
            textBox7.TextChanged += textBox7_TextChanged;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Calibri", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label8.Location = new Point(281, 189);
            label8.Name = "label8";
            label8.Size = new Size(54, 29);
            label8.TabIndex = 15;
            label8.Text = "Шаг";
            label8.Click += label8_Click;
            // 
            // textBox8
            // 
            textBox8.Location = new Point(223, 212);
            textBox8.Margin = new Padding(3, 4, 3, 4);
            textBox8.Name = "textBox8";
            textBox8.Size = new Size(37, 27);
            textBox8.TabIndex = 17;
            textBox8.TextChanged += textBox8_TextChanged;
            // 
            // textBox9
            // 
            textBox9.Location = new Point(223, 168);
            textBox9.Margin = new Padding(3, 4, 3, 4);
            textBox9.Name = "textBox9";
            textBox9.Size = new Size(37, 27);
            textBox9.TabIndex = 16;
            textBox9.TextChanged += textBox9_TextChanged;
            // 
            // textBox10
            // 
            textBox10.Location = new Point(337, 189);
            textBox10.Margin = new Padding(3, 4, 3, 4);
            textBox10.Name = "textBox10";
            textBox10.Size = new Size(82, 27);
            textBox10.TabIndex = 18;
            textBox10.TextChanged += textBox10_TextChanged;
            // 
            // button1
            // 
            button1.Location = new Point(14, 251);
            button1.Margin = new Padding(3, 4, 3, 4);
            button1.Name = "button1";
            button1.Size = new Size(187, 31);
            button1.TabIndex = 19;
            button1.Text = "Рассчитать";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Calibri", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label9.Location = new Point(14, 303);
            label9.Name = "label9";
            label9.Size = new Size(188, 29);
            label9.TabIndex = 20;
            label9.Text = "Уточнение корня";
            label9.Click += label9_Click;
            // 
            // textBox11
            // 
            textBox11.Location = new Point(14, 337);
            textBox11.Margin = new Padding(3, 4, 3, 4);
            textBox11.Multiline = true;
            textBox11.Name = "textBox11";
            textBox11.Size = new Size(405, 148);
            textBox11.TabIndex = 21;
            textBox11.TextChanged += textBox11_TextChanged;
            // 
            // button2
            // 
            button2.Location = new Point(236, 251);
            button2.Margin = new Padding(3, 4, 3, 4);
            button2.Name = "button2";
            button2.Size = new Size(183, 31);
            button2.TabIndex = 22;
            button2.Text = "Построить график";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // button3
            // 
            button3.Location = new Point(876, 495);
            button3.Margin = new Padding(3, 4, 3, 4);
            button3.Name = "button3";
            button3.Size = new Size(86, 29);
            button3.TabIndex = 23;
            button3.Text = "Назад";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Calibri", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label10.Location = new Point(157, 212);
            label10.Name = "label10";
            label10.Size = new Size(71, 29);
            label10.TabIndex = 24;
            label10.Text = "Y max";
            label10.Click += label10_Click;
            // 
            // label11
            // 
            label11.Font = new Font("Calibri", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label11.Location = new Point(341, 75);
            label11.Name = "label11";
            label11.Size = new Size(39, 29);
            label11.TabIndex = 26;
            label11.Text = "до";
            label11.Click += label11_Click;
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(974, 527);
            Controls.Add(label11);
            Controls.Add(label10);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(textBox11);
            Controls.Add(label9);
            Controls.Add(button1);
            Controls.Add(textBox10);
            Controls.Add(textBox8);
            Controls.Add(textBox9);
            Controls.Add(label8);
            Controls.Add(textBox7);
            Controls.Add(textBox6);
            Controls.Add(label7);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(textBox5);
            Controls.Add(label3);
            Controls.Add(chart1);
            Controls.Add(textBox4);
            Controls.Add(textBox3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(textBox1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(3, 4, 3, 4);
            Name = "Form2";
            Text = "Метод Ньютона";
            Load += Form2_Load;
            ((System.ComponentModel.ISupportInitialize)chart1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textBox1;
        private Label label1;
        private Label label2;
        private TextBox textBox3;
        private TextBox textBox4;
        private System.Windows.Forms.DataVisualization.Charting.Chart chart1;
        private Label label3;
        private TextBox textBox5;
        private Label label4;
        private Label label5;
        private Label label7;
        private TextBox textBox6;
        private TextBox textBox7;
        private Label label8;
        private TextBox textBox8;
        private TextBox textBox9;
        private TextBox textBox10;
        private Button button1;
        private Label label9;
        private TextBox textBox11;
        private Button button2;
        private Button button3;
        private Label label10;
        private Label label11;
    }
}