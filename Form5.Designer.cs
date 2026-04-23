namespace metodhord
{
    partial class Form5
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form5));
            chart1 = new System.Windows.Forms.DataVisualization.Charting.Chart();
            txtFunc = new TextBox();
            txtA = new TextBox();
            txtB = new TextBox();
            txtEps = new TextBox();
            txtMaxIter = new TextBox();
            btnSolve = new Button();
            btnPlot = new Button();
            lblResult = new Label();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            dgv = new DataGridView();
            button2 = new Button();
            ((System.ComponentModel.ISupportInitialize)chart1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgv).BeginInit();
            SuspendLayout();
            // 
            // chart1
            // 
            chartArea1.Name = "ChartArea1";
            chart1.ChartAreas.Add(chartArea1);
            legend1.Name = "Legend1";
            chart1.Legends.Add(legend1);
            chart1.Location = new Point(779, 15);
            chart1.Margin = new Padding(3, 4, 3, 4);
            chart1.Name = "chart1";
            series1.ChartArea = "ChartArea1";
            series1.Legend = "Legend1";
            series1.Name = "Series1";
            chart1.Series.Add(series1);
            chart1.Size = new Size(792, 549);
            chart1.TabIndex = 0;
            chart1.Text = "chart1";
            // 
            // txtFunc
            // 
            txtFunc.Font = new Font("Calibri", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 204);
            txtFunc.Location = new Point(11, 43);
            txtFunc.Margin = new Padding(3, 4, 3, 4);
            txtFunc.Name = "txtFunc";
            txtFunc.Size = new Size(211, 29);
            txtFunc.TabIndex = 1;
            txtFunc.TextChanged += txtFunc_TextChanged;
            // 
            // txtA
            // 
            txtA.Font = new Font("Calibri", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 204);
            txtA.Location = new Point(12, 125);
            txtA.Margin = new Padding(3, 4, 3, 4);
            txtA.Name = "txtA";
            txtA.Size = new Size(100, 29);
            txtA.TabIndex = 2;
            // 
            // txtB
            // 
            txtB.Font = new Font("Calibri", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 204);
            txtB.Location = new Point(122, 125);
            txtB.Margin = new Padding(3, 4, 3, 4);
            txtB.Name = "txtB";
            txtB.Size = new Size(100, 29);
            txtB.TabIndex = 3;
            // 
            // txtEps
            // 
            txtEps.Font = new Font("Calibri", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 204);
            txtEps.Location = new Point(69, 221);
            txtEps.Margin = new Padding(3, 4, 3, 4);
            txtEps.Name = "txtEps";
            txtEps.Size = new Size(100, 29);
            txtEps.TabIndex = 4;
            // 
            // txtMaxIter
            // 
            txtMaxIter.Font = new Font("Calibri", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 204);
            txtMaxIter.Location = new Point(69, 305);
            txtMaxIter.Margin = new Padding(3, 4, 3, 4);
            txtMaxIter.Name = "txtMaxIter";
            txtMaxIter.Size = new Size(100, 29);
            txtMaxIter.TabIndex = 5;
            // 
            // btnSolve
            // 
            btnSolve.Font = new Font("Calibri", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnSolve.Location = new Point(30, 365);
            btnSolve.Margin = new Padding(3, 4, 3, 4);
            btnSolve.Name = "btnSolve";
            btnSolve.Size = new Size(169, 41);
            btnSolve.TabIndex = 6;
            btnSolve.Text = "Решить уравнение";
            btnSolve.UseVisualStyleBackColor = true;
            btnSolve.Click += btnSolve_Click;
            // 
            // btnPlot
            // 
            btnPlot.Font = new Font("Calibri", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 204);
            btnPlot.Location = new Point(1111, 572);
            btnPlot.Margin = new Padding(3, 4, 3, 4);
            btnPlot.Name = "btnPlot";
            btnPlot.Size = new Size(158, 39);
            btnPlot.TabIndex = 7;
            btnPlot.Text = "Построить график";
            btnPlot.UseVisualStyleBackColor = true;
            btnPlot.Click += btnPlot_Click;
            // 
            // lblResult
            // 
            lblResult.Location = new Point(11, 445);
            lblResult.Name = "lblResult";
            lblResult.Size = new Size(198, 119);
            lblResult.TabIndex = 8;
            lblResult.Text = "Ответ:";
            lblResult.Click += lblResult_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Calibri", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label1.Location = new Point(63, 11);
            label1.Name = "label1";
            label1.Size = new Size(106, 22);
            label1.TabIndex = 9;
            label1.Text = "Функция f(x)";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Calibri", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label2.Location = new Point(63, 93);
            label2.Name = "label2";
            label2.Size = new Size(112, 22);
            label2.TabIndex = 10;
            label2.Text = "Отрезок [a;b]";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Calibri", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label3.Location = new Point(85, 189);
            label3.Name = "label3";
            label3.Size = new Size(78, 22);
            label3.TabIndex = 11;
            label3.Text = "Точность";
            label3.Click += label3_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Calibri", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label4.Location = new Point(40, 261);
            label4.Name = "label4";
            label4.Size = new Size(170, 22);
            label4.TabIndex = 12;
            label4.Text = "Максимум итераций";
            // 
            // dgv
            // 
            dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgv.Location = new Point(242, 15);
            dgv.Margin = new Padding(3, 4, 3, 4);
            dgv.Name = "dgv";
            dgv.RowHeadersWidth = 51;
            dgv.RowTemplate.Height = 24;
            dgv.Size = new Size(533, 549);
            dgv.TabIndex = 13;
            dgv.CellContentClick += dgv_CellContentClick;
            // 
            // button2
            // 
            button2.Location = new Point(11, 572);
            button2.Name = "button2";
            button2.Size = new Size(94, 39);
            button2.TabIndex = 15;
            button2.Text = "Назад";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // Form5
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1583, 624);
            Controls.Add(button2);
            Controls.Add(dgv);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(lblResult);
            Controls.Add(btnPlot);
            Controls.Add(btnSolve);
            Controls.Add(txtMaxIter);
            Controls.Add(txtEps);
            Controls.Add(txtB);
            Controls.Add(txtA);
            Controls.Add(txtFunc);
            Controls.Add(chart1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(3, 4, 3, 4);
            Name = "Form5";
            Text = "Метод хорд";
            Load += Form5_Load;
            ((System.ComponentModel.ISupportInitialize)chart1).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgv).EndInit();
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataVisualization.Charting.Chart chart1;
        private System.Windows.Forms.TextBox txtFunc;
        private System.Windows.Forms.TextBox txtA;
        private System.Windows.Forms.TextBox txtB;
        private System.Windows.Forms.TextBox txtEps;
        private System.Windows.Forms.TextBox txtMaxIter;
        private System.Windows.Forms.Button btnSolve;
        private System.Windows.Forms.Button btnPlot;
        private System.Windows.Forms.Label lblResult;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.DataGridView dgv;
        private Button button2;
    }
}

