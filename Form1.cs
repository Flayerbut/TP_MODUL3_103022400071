namespace TP_MODUL3_103022400071
{
    public partial class Form1 : Form
    {
        int angka1 = 0;
        int angka2 = 0;
        string operasi = "";

        public Form1()
        {
            InitializeComponent();
        }

        private void btn1_Click(object sender, EventArgs e)
        {
            textBox.Text += "1";
        }

        private void btn2_Click(object sender, EventArgs e)
        {
            textBox.Text += "2";
        }

        private void btn3_Click(object sender, EventArgs e)
        {
            textBox.Text += "3";
        }

        private void btn4_Click(object sender, EventArgs e)
        {
            textBox.Text += "4";
        }

        private void btn5_Click(object sender, EventArgs e)
        {
            textBox.Text += "5";
        }

        private void btn6_Click(object sender, EventArgs e)
        {
            textBox.Text += "6";
        }

        private void btn7_Click(object sender, EventArgs e)
        {
            textBox.Text += "7";
        }

        private void btn8_Click(object sender, EventArgs e)
        {
            textBox.Text += "8";
        }

        private void btn9_Click(object sender, EventArgs e)
        {
            textBox.Text += "9";
        }

        private void btn0_Click(object sender, EventArgs e)
        {
            textBox.Text += "0";
        }

        private void btnPlus_Click(object sender, EventArgs e)
        {
            angka1 = int.Parse(textBox.Text);
            operasi = "+";
            textBox.Text = "";
        }

        private void btnEquals_Click(object sender, EventArgs e)
        {
            angka2 = int.Parse(textBox.Text);

            if (operasi == "+")
            {
                int hasil = angka1 + angka2;
                textBox.Text = hasil.ToString();
            }
        }
    }
}
