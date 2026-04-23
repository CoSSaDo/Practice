using System.IO;
using System.Windows.Forms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Practice
{
    public partial class Form4 : Form
    {
        public Form4()
        {
            InitializeComponent();
        }

        private void Form4_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            var chmPath = Path.Combine(Application.StartupPath, "Help", "UserGuide.chm");

            if (!File.Exists(chmPath))
            {
                MessageBox.Show("Файл справки не найден:\n" + chmPath);
                return;
            }

            Help.ShowHelp(this, chmPath);
        }
    }
}
