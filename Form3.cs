using System;
using System.Windows.Forms;

namespace TestApp
{
    public partial class Form3 : Form
    {
        private AnswerProcessor processor;

        public Form3(AnswerProcessor p)
        {
            processor = p;
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            processor.SaveAnswer("Любимое животное", textBox1.Text);

            FormReport report = new FormReport(processor);
            report.Show();
            this.Hide();
        }
    }
}