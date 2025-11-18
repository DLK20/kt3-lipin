using System;
using System.Windows.Forms;

namespace TestApp
{
    public partial class FormReport : Form
    {
        public FormReport(AnswerProcessor processor)
        {
            InitializeComponent();
            textBox1.Multiline = true;
            textBox1.Text = processor.GetReport();
        }
    }
}