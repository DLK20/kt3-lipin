namespace TestApp
{
    partial class FormReport
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TextBox textBox1;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.SuspendLayout();

            this.textBox1.Location = new System.Drawing.Point(10, 10);
            this.textBox1.Multiline = true;
            this.textBox1.ReadOnly = true;
            this.textBox1.Size = new System.Drawing.Size(350, 80);

            this.ClientSize = new System.Drawing.Size(380, 230);
            this.Controls.Add(this.textBox1);
            this.Text = "Отчёт";

            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}