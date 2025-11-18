using System;
using System.Windows.Forms;

namespace TestApp
{
    public partial class Form2 : Form
    {
        private AnswerProcessor processor;

        public Form2(AnswerProcessor p)
        {
            processor = p;
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            processor.SaveAnswer("Любимая игра", textBox1.Text);

            Form3 f3 = new Form3(processor);
            f3.Show();
            this.Hide();
        }
    }
}