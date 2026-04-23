using metodhord;
using praktika;
using System.Reflection.Emit;

namespace Practice
{
    public partial class Form1 : Form
    {
        string bisectionText = "Берётся интервал [a,b], где функция меняет знак. На каждом шаге: делим интервал пополам, затем выбираем ту половину, где знак функции меняется. Постепенно сужаем интервал до корня.";

        string chordText = "Через две точки графика функции проводится прямая (хорда), и точка её пересечения с осью x берётся как новое приближение корня.";

        string newtonText = "В текущей точке проводится касательная к графику функции, и точка её пересечения с осью x используется как следующее приближение корня.";

        public Form1()
        {
            InitializeComponent();
        }


        private void Form1_Load(object sender, EventArgs e)
        {
            label3.Visible = false;
            label5.Visible = false;
            pictureBox2.Visible = false;
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
        }
        private void ShowMethod(string text, Image img)
        {
            label3.Visible = true;
            pictureBox2.Visible = true;

            label3.Text = text;
            pictureBox2.Image = img;
        }
        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button7_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form3 form3 = new Form3();
            form3.Show();
        }

        private void button1_MouseEnter(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void Button_MouseEnter(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form5 form5 = new Form5();
            form5.Show();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Form2 form2 = new Form2();
            form2.Show();
        }
        private void button4_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click_1(object sender, EventArgs e)
        {

        }

        private void pictureBox3_Click_1(object sender, EventArgs e)
        {

        }

        private void pictureBox4_Click_1(object sender, EventArgs e)
        {

        }

        private void label3_Click_2(object sender, EventArgs e)
        {

        }

        private void button4_Click_1(object sender, EventArgs e)
        {
            ShowMethod(bisectionText, Properties.Resources.Рисунок1);
        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void button5_Click_1(object sender, EventArgs e)
        {
            ShowMethod(chordText, Properties.Resources.Рисунок2);
        }

        private void button6_Click(object sender, EventArgs e)
        {
            ShowMethod(newtonText, Properties.Resources.Рисунок3);
        }

        private void button8_Click(object sender, EventArgs e)
        {
            Form4 form4 = new Form4();
            form4.Show();
        }
    }
}
