namespace TestApp
{
    partial class Form3
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Button button1;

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
            this.button1 = new System.Windows.Forms.Button();
            this.SuspendLayout();

            this.textBox1.Location = new System.Drawing.Point(20, 20);
            this.textBox1.Size = new System.Drawing.Size(350, 28);

            this.button1.Location = new System.Drawing.Point(20, 60);
            this.button1.Size = new System.Drawing.Size(120, 30);
            this.button1.Text = "Ответить";
            this.button1.Click += new System.EventHandler(this.button1_Click);

            this.ClientSize = new System.Drawing.Size(380, 150);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.button1);
            this.Text = "Вопрос 3: Ваше Любимое животное?";

            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}