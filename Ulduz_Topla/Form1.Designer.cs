namespace Ulduz_toplama
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.Timer timer2;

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
            components = new System.ComponentModel.Container();
            panel1 = new System.Windows.Forms.Panel();
            button1 = new System.Windows.Forms.Button();
            label1 = new System.Windows.Forms.Label();
            label2 = new System.Windows.Forms.Label();
            button2 = new System.Windows.Forms.Button();
            timer1 = new System.Windows.Forms.Timer(components);
            timer2 = new System.Windows.Forms.Timer(components);
            panel1.SuspendLayout();
            SuspendLayout();

            panel1.Dock = System.Windows.Forms.DockStyle.Top;
            panel1.Height = 60;
            panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            panel1.BackColor = System.Drawing.Color.FromArgb(240, 240, 240);

            button1.Text = "Başla";
            button1.Location = new System.Drawing.Point(12, 12);
            button1.Size = new System.Drawing.Size(100, 32);
            button1.Font = new System.Drawing.Font("Segoe UI", 10);
            button1.Click += new System.EventHandler(button1_Click);

            label1.Text = "Xal: 0";
            label1.Location = new System.Drawing.Point(140, 18);
            label1.AutoSize = true;
            label1.Font = new System.Drawing.Font("Segoe UI", 12, System.Drawing.FontStyle.Bold);

            label2.Text = "Vaxt: 30";
            label2.Location = new System.Drawing.Point(430, 18);
            label2.AutoSize = true;
            label2.Font = new System.Drawing.Font("Segoe UI", 12, System.Drawing.FontStyle.Bold);

            panel1.Controls.Add(button1);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(label2);

            button2.Text = "★";
            button2.Size = new System.Drawing.Size(50, 50);
            button2.Location = new System.Drawing.Point(300, 200);
            button2.BackColor = System.Drawing.Color.Gainsboro;
            button2.ForeColor = System.Drawing.Color.Orange;
            button2.Font = new System.Drawing.Font("Segoe UI Symbol", 18);
            button2.TabStop = false;
            button2.Visible = false;
            button2.Click += new System.EventHandler(button2_Click);

            timer1.Interval = 1000;
            timer1.Tick += new System.EventHandler(timer1_Tick);

            timer2.Interval = 800;
            timer2.Tick += new System.EventHandler(timer2_Tick);

            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(560, 420);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            BackColor = System.Drawing.Color.FromArgb(240, 240, 240);
            Text = "Ulduz toplama";
            Controls.Add(button2);
            Controls.Add(panel1);
            Load += new System.EventHandler(Form1_Load);

            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
