using System;
using System.Windows.Forms;

namespace TestApp
{
    public partial class Form1 : Form
    {
        AnswerProcessor processor = new AnswerProcessor();

        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            processor.SaveAnswer("Любимый сериал", textBox1.Text);

            Form2 f2 = new Form2(processor);
            f2.Show();
            this.Hide();
        }
    }
}